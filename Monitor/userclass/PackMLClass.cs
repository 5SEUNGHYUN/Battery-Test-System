using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Monitor.userclass.GlobalClass;

namespace Monitor.userclass
{
    public class PackMLClass
    {
        int current_status = (int)CURRENT_STATE.UNDEFINED;
        int pre_holdidng_status = (int)CURRENT_STATE.UNDEFINED; // holding 전 상태 : HELD에서 다시 EXECUTE 원복 시 사용
        int pre_status = (int)CURRENT_STATE.UNDEFINED; // 전 상태
        int current_mode = (int)CURRENT_MODE.LOCAL;
        private object _lock = new object();
        private MQTTClientClass sbc;
        private PLCS7LinknetClass plc;
        private int floor = 0;

        #region PackML Current State
        public enum BLOCK_CHECK_COMMAND
        {
            NONE=0,
            JOG_UP,
        }

        public bool Block(BLOCK_CHECK_COMMAND bcm) // process interlock 추 후 추가 - 현재(24.03.06) 임시로 되어있음
        {
            bool block = false;
            switch (bcm)
            {
                case BLOCK_CHECK_COMMAND.NONE:
                    break;
                case BLOCK_CHECK_COMMAND.JOG_UP:
                    if (current_status == (int)CURRENT_STATE.HELD) block = true;
                    break;
            }
            return block;
        }

        public void SetSbc(MQTTClientClass sbc)
        {
            this.sbc = sbc;
        }

        public void SetPlc(PLCS7LinknetClass plc, string floor)
        {
            this.plc = plc;
            int setfloor = 0;
            int.TryParse(floor, out setfloor);
            if (setfloor > 0) this.floor = setfloor - 1;
            else this.floor = setfloor;
        }

        private bool SendEqp(int cs, int floor)
        {
            bool ret = false;
            if (sbc != null)
            {
                sbc.CurrentState = cs;
                ret = true;
            }
            try
            {
                if (plc != null)
                {
                    plc.PackML_Set(floor, (short)cs);
                    ret = true;
                }
                else ret = false;
            }
            catch
            { }
            return ret;
        }

        public bool Set(CURRENT_STATE cs)
        {
            bool ret = false;
            lock (_lock)
            {
                if (cs == CURRENT_STATE.HOLDING)
                {
                    pre_holdidng_status = current_status;
                }
                if (current_status != (int)cs) pre_status = current_status;
                current_status = (int)cs;
                ret = SendEqp(current_status, floor);
            }
            return ret;
        }

        public bool ErrorSet(bool held, bool suspend, bool stopping)
        {
            bool ret = false;

            lock (_lock)
            {
                if (held)
                {

                }
                else if (suspend)
                {

                }
                else // stopped
                {
                    
                }
            }
            return ret;
        }

        public void Set(int sbc_cs, bool change)
        {
            lock (_lock)
            {
                if (change)
                {
                    if (current_status == (int)CURRENT_STATE.EXECUTE)
                    {
                        current_status = sbc_cs;
                    }
                    else if (sbc_cs == (int)CURRENT_STATE.COMPLETE)
                    {
                        if (current_mode == (int)CURRENT_MODE.PRODUCT || current_mode == (int)CURRENT_MODE.CALIBRATION || current_mode == (int)CURRENT_MODE.MAINT)
                        {
                            current_status = (int)CURRENT_STATE.COMPLETING;
                        }
                        else
                        {
                            current_status = sbc_cs;
                        }
                    }
                    SendEqp(current_status, floor);
                }
            }
        }

        public int PreGet()
        {
            return pre_status;
        }

        public int PreHoldingGet()
        {
            return pre_holdidng_status;
        }

        public void PreHoldingSet()
        {
            lock (_lock)
            {
                current_status = pre_holdidng_status;
                SendEqp(current_status, floor);
            }
        }

        public int Get()
        {
            return current_status;
        }
        #endregion

        #region Mode
        public bool ModeChangeReq { get; set; } // production mode에서 사용, resetting에서 tray loading 전 mode 변경
        public int ModeChangeIndex { get; set; }
        //current_mode
        public bool SetMode(int cm)
        {
            bool ret = false;
            lock (_lock)
            {
                current_mode = cm;
                ret = SendEqpMode(current_mode);
            }
            return ret;
        }

        public int GetMode()
        {
            return current_mode;
        }

        private bool SendEqpMode(int cm)
        {
            bool ret = false;
            if (sbc != null)
            {
                sbc.CurrentMode = cm;
                ret = true;
            }
            return ret;
        }
        #endregion
    }
}
