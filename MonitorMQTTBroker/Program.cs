using MQTTnet;
using MQTTnet.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MonitorMQTTBroker
{
    static class Program
    {
#if false
        /// <summary>
        /// 해당 애플리케이션의 주 진입점입니다.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
#else
       static async Task Main()
        {
            Console.WriteLine("Starting MQTT Broker...");

            // MQTT 브로커 초기화
            var mqttServer = await StartMqttBroker();

            Console.WriteLine("MQTT Broker is running. Press Ctrl+C to exit.");

            // 브로커 실행을 유지하기 위해 무한 대기
            var exitEvent = new ManualResetEventSlim();
            Console.CancelKeyPress += (s, e) =>
            {
                e.Cancel = true;
                Console.WriteLine("Stopping MQTT Broker...");
                exitEvent.Set();
            };

            exitEvent.Wait();

            // 종료 처리
            await mqttServer.StopAsync();
            Console.WriteLine("MQTT Broker stopped.");
        }

        static async Task<MqttServer> StartMqttBroker()
        {
            var options = new MqttServerOptionsBuilder()
                .WithDefaultEndpoint()
                .WithDefaultEndpointPort(1884) // 포트
                .Build();

            var mqttServer = new MqttFactory().CreateMqttServer(options);
            
            // 메시지 가로채기 이벤트 핸들러 등록
            //mqttServer.InterceptingPublishAsync += MqttServer_InterceptingPublishAsync;

            // 브로커 시작
            await mqttServer.StartAsync();
            return mqttServer;
        }

        private static Task MqttServer_InterceptingPublishAsync(InterceptingPublishEventArgs arg)
        {
            Console.WriteLine($"Message received on topic: {arg.ApplicationMessage.Topic}");
            return Task.CompletedTask;
        }
#endif
    }
}
