// *** Server
using Essentium3D.SmartFeeder.Enums;
using Essentium3D.SmartFeeder.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace MyTcpServer
{
    class Program
    {
        const int NumberOfCanisters = 4;
        static int Main(string[] args)
        {
            try
            {
                StartListener(8888, (int moduleId) => (moduleId < NumberOfCanisters && moduleId >= 0) || Enum.IsDefined(typeof(ModuleIds), moduleId)).Wait();
                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex);
                return -1;
            }
        }

        private static async Task StartListener(int port, Func<int,bool> validateModuleId)
        {
            var headSwitches = new bool[2] {false, false};
            var preloadSwitches = new bool[NumberOfCanisters] { true, true, true, true };
            var tcpListener = TcpListener.Create(port);
            tcpListener.Start();
            for (; ; )
            {
                Console.WriteLine("[Server] waiting for clients...");
                using (var tcpClient = await tcpListener.AcceptTcpClientAsync())
                {

                    try
                    {
                        int nullCounter = 0;
                        Console.WriteLine("[Server] Client has connected");
                        using (var networkStream = tcpClient.GetStream())
                        using (var reader = new StreamReader(networkStream))
                        using (var writer = new StreamWriter(networkStream) { AutoFlush = true })
                        {
                            Task.Run(async () => {
                                while (tcpClient.Connected)
                                {
                                    lock (writer)
                                    {
                                        ResponseMessage resultStatus = new ResponseMessage()
                                        {
                                            Response = Response.STATUS,
                                            ModuleId = 0,
                                            Parameters = new List<int>() { 2, 2, 2, 2 }
                                        };
                                        writer.WriteLine(resultStatus.Message);
                                    }
                                    await Task.Delay(1000);
                                }
                            });
                            while(tcpClient.Connected)
                            {
                                var buffer = new byte[4096];
                                Console.WriteLine("[Server] Reading from client");
                                try
                                {

                                    var request = await reader.ReadLineAsync();

                                    if (string.IsNullOrEmpty(request))
                                    {
                                        if (nullCounter++ > 5)
                                            break;
                                        else
                                            continue;
                                    }

                                    nullCounter = 0;

                                    var command = CommandMessage.ValidCommandMessage(request, validateModuleId);

                                    
                                    Console.WriteLine($"[Server] Client wrote: {request}");
                                    if (command != null)
                                    {
                                        ResponseMessage response = new ResponseMessage()
                                        {
                                            Response = Response.RUNOUT,
                                            ModuleId = command.ModuleId,
                                            Parameters = new List<int>()

                                        };
                                        bool isSupported = true;
                                        switch (command.Command)
                                        {
                                            case Command.GET_VERSION:
                                                response.Response = Response.VERSION;
                                                response.Parameters = new List<int> { 2, 0, 0 };
                                                break;
                                            case Command.TEST:
                                                break;
                                            case Command.LOAD:
                                                response.Response = Response.LOADING;
                                                Task.Run(() =>
                                                {
                                                    lock (writer)
                                                    {
                                                        var delayedMsg = new ResponseMessage()
                                                        {
                                                            ModuleId = response.ModuleId,
                                                            Response = Response.HEADSWITCH_PRESSED
                                                        };
                                                        Task.Delay(2000).Wait();
                                                        headSwitches[response.ModuleId / 2] = true;
                                                        writer.WriteLine(delayedMsg.Message);
                                                        Console.WriteLine($"[Server] Sending response {delayedMsg.Message}");
                                                    }
                                                });
                                                break;
                                            case Command.STOP:
                                                response.Response = Response.STOPPED;
                                                break;
                                            case Command.UNLOAD:
                                                response.Response = Response.UNLOADING;
                                                Task.Run(() =>
                                                {
                                                    lock (writer)
                                                    {
                                                        var delayedMsg = new ResponseMessage()
                                                        {
                                                            ModuleId = response.ModuleId,
                                                            Response = Response.HEADSWITCH,
                                                            Parameters = new List<int>() { 0 }

                                                        };
                                                        Task.Delay(1000).Wait();
                                                        headSwitches[response.ModuleId / 2] = false;
                                                        writer.WriteLine(delayedMsg.Message);
                                                        Console.WriteLine($"[Server] Sending response {delayedMsg.Message}");
                                                        delayedMsg = new ResponseMessage()
                                                        {
                                                            ModuleId = response.ModuleId,
                                                            Response = Response.UNLOAD_DONE,
                                                        };
                                                        Task.Delay(2000).Wait();
                                                        preloadSwitches[response.ModuleId] = false;
                                                        writer.WriteLine(delayedMsg.Message);
                                                        Console.WriteLine($"[Server] Sending response {delayedMsg.Message}");
                                                        delayedMsg = new ResponseMessage()
                                                        {
                                                            ModuleId = response.ModuleId,
                                                            Response = Response.PRELOADED,
                                                        };
                                                        Task.Delay(2000).Wait();
                                                        preloadSwitches[response.ModuleId] = true;
                                                        writer.WriteLine(delayedMsg.Message);
                                                        Console.WriteLine($"[Server] Sending response {delayedMsg.Message}");
                                                    }
                                                });

                                                break;
                                            case Command.MOVE_STEPS:
                                                response.Response = Response.MOVING;
                                                break;
                                            case Command.GET_PRELOAD:
                                                response.Response = Response.PRELOAD_SENSOR;
                                                response.Parameters = new List<int> { preloadSwitches[response.ModuleId] ? 1: 0};
                                                break;
                                            case Command.GET_HEADSWITCH:
                                                response.Response = Response.HEADSWITCH;
                                                response.Parameters = new List<int> { headSwitches[response.ModuleId/2] ? 1 : 0 };
                                                break;
                                            case Command.JOG_DOWN:
                                            case Command.JOG_UP:
                                                response.Response = Response.JOGGING;
                                                break;
                                            case Command.RESET_MOTOR:
                                                response.Response = Response.MOTOR_RESET_OK;
                                                break;
                                            default:
                                                isSupported = false;
                                                break;
                                        }

                                        if(isSupported)
                                        {
                                            await writer.WriteAsync(response.Message);
                                            Console.WriteLine($"[Server] Sending response {response.Message}");
                                        }

                                    }
                                    else
                                    {
                                        Console.WriteLine($"[Server] Invalid command, is null");
                                        continue;
                                    }
                                }
                                catch
                                {
                                    
                                }

                                await Task.Delay(100);
                            }
                            //for (int i = 0; i < 5; i++)
                            //{
                            //    await writer.WriteLineAsync("I am the server! HAHAHA!");
                            //    Console.WriteLine("[Server] Response has been written");
                            //    await Task.Delay(TimeSpan.FromSeconds(1));
                            //}
                        }
                    }
                    catch (Exception)
                    {
                        Console.WriteLine("[Server] client connection lost");
                    }
                }
            }
        }
    }


}



