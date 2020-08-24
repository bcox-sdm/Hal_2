using Essentium3D.Agito.StateMachine;
using Essentium3D.Agito.StateMachine.Process;
using Essentium3D.HAL.Builder.Products.HSE_Components;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Argus.Dictionaries
{
    public static class Commands
    {

        public static PrintProcess process = new PrintProcess(new SingleHeadHSE());

        public static List<Command> CommandList = new List<Command>() {
            new Command(){ CommandString="Connect",Description="Connect with AMC printer", Order=1 ,Process= (P)=> { process.Connect();  }  },
            new Command(){ CommandString="Home",Description="Home the axes", Order=2 ,Process= (P)=> {
                    Task.Run(()=>{
                        process.Home();
                    });
                }
            },
            new Command(){ CommandString="Help",Description="Show all command and information", Order=999 ,Process= (P)=> {
                                                        Console.WriteLine();
                                                        foreach(Command command in CommandList.OrderBy(c=>c.Order)){
                                                            Console.WriteLine("Command: " + command.CommandString +" Description: " +  command.Description  );
                                                        }
                                                    }},
            new Command(){ CommandString="Hozzle",Description="Hozzle {0} : {0}=ON,OFF", Order=2 ,Process= (P)=> {
                                                        Console.WriteLine("No Sopported option");
                                                        //if ( P==null)
                                                        //{
                                                        //   Console.WriteLine("Parameters Invalid please review the help");
                                                        //   return;
                                                        //}
                                                        // if ( P.Count==0)
                                                        //{
                                                        //   Console.WriteLine("Parameters Invalid please review the help");
                                                        //   return;
                                                        //}
                                                        //bool status = P[0].ToUpper()=="ON"?true:false;
                                                        
                                                    }},
            new Command(){ CommandString="JogXY",Description="Jog {0} {1}: {0}=X,Y {1}=Relative Move mm", Order=3 ,Process= (P)=> {
                                                        if ( P==null)
                                                        {
                                                           Console.WriteLine("Parameters Invalid please review the help");
                                                           return;
                                                        }
                                                        if ( P.Count<2)
                                                        {
                                                           Console.WriteLine("Parameters Invalid please review the help");
                                                           return;
                                                        }
                                                        HSE_AxisID axe;
                                                        switch(P[0].ToUpper())
                                                        {
                                                            case "X":
                                                                axe = HSE_AxisID.X0; 
                                                                break;
                                                            case "Y":
                                                                axe = HSE_AxisID.Y0;
                                                                break;
                                                            default:
                                                                axe = HSE_AxisID.X0;
                                                                break;


                                                        }
                                                        int distance= int.Parse(P[1]);
                                                        process.SetXYDistance(distance);

                                                        Task.Run(() => {
                                                            if (distance>0){ process.Jog(axe, Agito.Domain.JogType.DISTANCE,Agito.Domain.Directions.POSITIVE); }
                                                            else{process.Jog(axe, Agito.Domain.JogType.DISTANCE,Agito.Domain.Directions.NEGATIVE); }
                                                        });
                                                    }},
            new Command(){ CommandString="JogZ",Description="Jog {0} {1}: {0}=Z  {1}=Relative Move mm", Order=3 ,Process= (P)=> {
                                                        if ( P==null)
                                                        {
                                                           Console.WriteLine("Parameters Invalid please review the help");
                                                           return;
                                                        }
                                                        if ( P.Count<2)
                                                        {
                                                           Console.WriteLine("Parameters Invalid please review the help");
                                                           return;
                                                        }
                                                        string axe= P[0].ToUpper();
                                                        int distance= int.Parse(P[1]);
                                                        process.SetZDistance(distance);

                                                        Task.Run(() => {
                                                            if (distance>0){ process.Jog(HSE_AxisID.Z1, Agito.Domain.JogType.DISTANCE,Agito.Domain.Directions.POSITIVE); }
                                                            else{process.Jog(HSE_AxisID.Z1, Agito.Domain.JogType.DISTANCE,Agito.Domain.Directions.NEGATIVE); }
                                                        });
                                                    }},

            new Command(){ CommandString="JogE",Description="Jog {0} {1}: {0}=E  {1}=Relative Move mm", Order=3 ,Process= (P)=> {
                                                        if ( P==null)
                                                        {
                                                           Console.WriteLine("Parameters Invalid please review the help");
                                                           return;
                                                        }
                                                        if ( P.Count<2)
                                                        {
                                                           Console.WriteLine("Parameters Invalid please review the help");
                                                           return;
                                                        }
                                                        string axe= P[0].ToUpper();
                                                        int distance= int.Parse(P[1]);
                                                        process.SetEDistance(distance);

                                                        Task.Run(() => {
                                                            if (distance>0){ process.Jog(HSE_AxisID.E0, Agito.Domain.JogType.DISTANCE,Agito.Domain.Directions.POSITIVE); }
                                                            else{process.Jog(HSE_AxisID.E0, Agito.Domain.JogType.DISTANCE,Agito.Domain.Directions.NEGATIVE); }
                                                        });
                                                    }},


            new Command(){ CommandString="File",Description="File {0} : {0}=full file path with name", Order=4 ,Process= (P)=> {
                                                        if ( P==null)
                                                        {
                                                           Console.WriteLine("Parameters Invalid please review the help");
                                                           return;
                                                        }
                                                         if ( P.Count==0)
                                                        {
                                                           Console.WriteLine("Parameters Invalid please review the help");
                                                           return;
                                                        }
                                                        FileInfo  file = new FileInfo(P[0]);
                                                        if (!file.Exists){
                                                                 Console.WriteLine("The file doesn't exist");
                                                                 return;
                                                        }
                                                          process.SelectFile(file.Name,file.DirectoryName+"\\");
                                                        //new PrinterDispatcher(new AppSetting(),new OrchestratorClient(new AppSetting())).SelectFile(new Client.Dto.SelectFilePrinterHandler(){FileDirectory=file.DirectoryName,FileName=file.Name });
                                                    }},
            new Command(){ CommandString="Print",Description="Start printing", Order=5 ,Process= (P)=> {
                                                        process.Start();
                                                        //new PrinterDispatcher(new AppSetting(),new OrchestratorClient(new AppSetting())).Start();
                                                    }},
            new Command(){ CommandString="Abort",Description="Abort", Order=5 ,Process= (P)=> {
                                                        process.Abort();
                                                        //new PrinterDispatcher(new AppSetting(),new OrchestratorClient(new AppSetting())).Abort();
                                                    }},
            new Command(){ CommandString="Halt",Description="Halt", Order=5 ,Process= (P)=> {
               process.Halt();
                                                        //new PrinterDispatcher(new AppSetting(),new OrchestratorClient(new AppSetting())).Halt();
                                                    }},
            new Command(){ CommandString="AutoBed",Description="Run AutoBed Level", Order=5 ,Process= (P)=> {
                    Console.WriteLine("No Sopported option");
                }
            },
            new Command(){ CommandString="Utility",Description="Run Utility Mode", Order=5 ,Process= (P)=> {
                                                        //new PrinterDispatcher(new AppSetting(),new OrchestratorClient(new AppSetting())).Utility(0,0);
                                                    }},
            new Command(){ CommandString="ResetComponent",Description="Reset Component Errors", Order=5 ,Process= (P)=> {
                                                        //new PrinterDispatcher(new AppSetting(),new OrchestratorClient(new AppSetting())).ResetComponents();
                                                    }},
            new Command(){ CommandString="ResetAxes",Description="Reset Axes Error", Order=5 ,Process= (P)=> {
                                                        //new PrinterDispatcher(new AppSetting(),new OrchestratorClient(new AppSetting())).ResetAxesErrors();
                                                    }},
            new Command(){ CommandString="RecoverBedlevel",Description="Recover bed level error", Order=5 ,Process= (P)=> {
                                                        //new PrinterDispatcher(new AppSetting(),new OrchestratorClient(new AppSetting())).RecoverBedLevel();
                                                    }},
            new Command(){ CommandString="OutRecoveryMode",Description="Exit of recovery Mode", Order=5 ,Process= (P)=> {
                                                        //new PrinterDispatcher(new AppSetting(),new OrchestratorClient(new AppSetting())).Start();
                                                    }},
            new Command(){ CommandString="SetJogVelocity",Description="Set Jog Velocity for X and Y", Order=5 ,Process= (P)=> {
                                                        if ( P==null)
                                                        {
                                                           Console.WriteLine("Parameters Invalid please review the help");
                                                           return;
                                                        }
                                                         if ( P.Count==0)
                                                        {
                                                           Console.WriteLine("Parameters Invalid please review the help");
                                                           return;
                                                        }
                                                         double value  = double.Parse(P[0]);
                                                        process.SetXYVelocity(value);
                                                        process.SetXYVelocity(value);
                                                    }},
            new Command(){ CommandString="SetJogZVelocity",Description="Set Jog Velocity for Z", Order=5 ,Process= (P)=> {
                                                        if ( P==null)
                                                        {
                                                           Console.WriteLine("Parameters Invalid please review the help");
                                                           return;
                                                        }
                                                         if ( P.Count==0)
                                                        {
                                                           Console.WriteLine("Parameters Invalid please review the help");
                                                           return;
                                                        }
                                                         double value  = double.Parse(P[0]);
                                                        process.SetZVelocity(value);
                                                        //new PrinterDispatcher(new AppSetting(),new OrchestratorClient(new AppSetting())).SetJogZVelocity(value);
                                                    }},
             new Command(){ CommandString="SetJogEVelocity",Description="Set Jog Velocity for E", Order=5 ,Process= (P)=> {
                                                        if ( P==null)
                                                        {
                                                           Console.WriteLine("Parameters Invalid please review the help");
                                                           return;
                                                        }
                                                         if ( P.Count==0)
                                                        {
                                                           Console.WriteLine("Parameters Invalid please review the help");
                                                           return;
                                                        }
                                                         double value  = double.Parse(P[0]);
                                                        process.SetEVelocity(value);
                                                        //new PrinterDispatcher(new AppSetting(),new OrchestratorClient(new AppSetting())).SetJogEVelocity(value);
                                                    }},
             new Command(){ CommandString="SetHozzleTemp",Description="Set Hozzle temperature for E", Order=5 ,Process= (P)=> {
                                                        if ( P==null)
                                                        {
                                                           Console.WriteLine("Parameters Invalid please review the help");
                                                           return;
                                                        }
                                                         if ( P.Count==0)
                                                        {
                                                           Console.WriteLine("Parameters Invalid please review the help");
                                                           return;
                                                        }
                                                        double value  = double.Parse(P[0]);
                                                        //new PrinterDispatcher(new AppSetting(),new OrchestratorClient(new AppSetting())).SetHozzleTargetTemp(value);
                                                    }},
        };

    }


}
