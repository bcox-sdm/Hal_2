using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse240.Interfaces;
using Essentium3D.Hse280.Interfaces;
using System;

namespace Essentium3D.Agito.StateMachine.Extensions
{
    public static class Extensions
    {
        public static bool IsHse240(this IHse hseBase)
        {
            if (hseBase is IHse240)
            {
                return true;
            }

            return false;
        }

        public static bool IsHse280(this IHse hseBase)
        {
            if (hseBase is IHse280)
            {
                return true;
            }

            return false;
        }

        public static void StopCNC(this IHse hseBase)
        {
            (hseBase as IHse240)?.StopCNC();
            (hseBase as IHse280)?.StopCNC();
        }

        public static void StartCNC(this IHse hseBase)
        {
            (hseBase as IHse240)?.StartCNC();
            (hseBase as IHse280)?.StartCNC();
        }

        public static void RestartCNC(this IHse hseBase)
        {
            (hseBase as IHse240)?.RestartCNC();
            (hseBase as IHse280)?.RestartCNC();
        }

        public static void AbortCNC(this IHse hseBase)
        {
            (hseBase as IHse240)?.AbortCNC();
            (hseBase as IHse280)?.AbortCNC();
        }

        public static string ReportPrintProgress(this IHse hseBase)
        {
            if (hseBase.IsHse240())
            {
                return (hseBase as IHse240).ReportPrintProgress();
            }
            else if (hseBase.IsHse280())
            {
                return (hseBase as IHse280).ReportPrintProgress();
            }
            else
            {
                throw new NotImplementedException();
            }
        }

        public static void SetPrintPaused(this IHse hseBase, bool paused)
        {
            if (hseBase.IsHse280())
            {
                (hseBase as IHse280).IsPrintPaused = paused;
            }
            else // TODO: 240 version
            {
                throw new NotImplementedException();
            }
        }

        public static bool IsPrintPaused(this IHse hseBase)
        {
            if (hseBase.IsHse280())
            {
                return (hseBase as IHse280).IsPrintPaused;
            }
            else // TODO: 240 version
            {
                throw new NotImplementedException();
            }
        }

        public static bool IsPrinting(this IHse hseBase)
        {
            if (hseBase.IsHse280())
            {
                return (hseBase as IHse280).IsPrinting;
            }
            else // TODO: 240 version
            {
                throw new NotImplementedException();
            }
        }

        public static bool IsSynchronized(this IHse hseBase)
        {
            if (hseBase.IsHse240())
            {
                return true;
            }
            else if (hseBase.IsHse280())
            {
                return (hseBase as IHse280).IsSynchronized;
            }
            else
            {
                throw new NotImplementedException();
            }
        }

        public static bool IsJogging(this IHse hseBase, AxisId id)
        {
            if (hseBase.IsHse240())
            {
                return (hseBase as IHse240).IsJogging(id);
            }
            else if (hseBase.IsHse280())
            {
                return (hseBase as IHse280).IsJogging(id);
            }
            else
            {
                throw new NotImplementedException();
            }
        }

        public static void Jog(this IHse hseBase, AxisId id, JogType jogType, Directions direction)
        {
            //(hseBase as IHse240)?.Jog(id, jogType, direction);
            (hseBase as IHse280)?.Jog(id, jogType, direction);
        }

        public static double XYSpeed(this IHse hseBase)
        {
            if (hseBase.IsHse280())
            {
                return (hseBase as IHse280).XYSpeed;
            }
            //else if (hseBase.IsHse240())
            //{
            //    return (hseBase as IHse240).ZSpeed;
            //}
            else
            {
                throw new NotImplementedException();
            }
        }
        
        public static double ZSpeed(this IHse hseBase)
        {
            if (hseBase.IsHse280())
            {
                return (hseBase as IHse280).ZSpeed;
            }
            //else if (hseBase.IsHse240())
            //{
            //    return (hseBase as IHse240).ZSpeed;
            //}
            else
            {
                throw new NotImplementedException();
            }
        }
        
        public static double ESpeed(this IHse hseBase)
        {
            if (hseBase.IsHse280())
            {
                return (hseBase as IHse280).ESpeed;
            }
            //else if (hseBase.IsHse240())
            //{
            //    return (hseBase as IHse240).ZSpeed;
            //}
            else
            {
                throw new NotImplementedException();
            }
        }
        
        public static double XYDistance(this IHse hseBase)
        {
            if (hseBase.IsHse280())
            {
                return (hseBase as IHse280).XYDistance;
            }
            //else if (hseBase.IsHse240())
            //{
            //    return (hseBase as IHse240).ZSpeed;
            //}
            else
            {
                throw new NotImplementedException();
            }
        }
        
        public static double ZDistance(this IHse hseBase)
        {
            if (hseBase.IsHse280())
            {
                return (hseBase as IHse280).ZDistance;
            }
            //else if (hseBase.IsHse240())
            //{
            //    return (hseBase as IHse240).ZSpeed;
            //}
            else
            {
                throw new NotImplementedException();
            }
        }
        
        public static double EDistance(this IHse hseBase)
        {
            if (hseBase.IsHse280())
            {
                return (hseBase as IHse280).EDistance;
            }
            //else if (hseBase.IsHse240())
            //{
            //    return (hseBase as IHse240).ZSpeed;
            //}
            else
            {
                throw new NotImplementedException();
            }
        }
        
        public static void SetXYSpeed(this IHse hseBase, double val)
        {
            if (hseBase.IsHse280())
            {
                (hseBase as IHse280).XYSpeed = val;
            }
            //else if (hseBase.IsHse240())
            //{
            //    return (hseBase as IHse240).ZSpeed;
            //}
            else
            {
                throw new NotImplementedException();
            }
        }
        
        public static void SetZSpeed(this IHse hseBase, double val)
        {
            if (hseBase.IsHse280())
            {
                (hseBase as IHse280).ZSpeed = val;
            }
            //else if (hseBase.IsHse240())
            //{
            //    return (hseBase as IHse240).ZSpeed;
            //}
            else
            {
                throw new NotImplementedException();
            }
        }
        
        public static void SetESpeed(this IHse hseBase, double val)
        {
            if (hseBase.IsHse280())
            {
                (hseBase as IHse280).ESpeed = val;
            }
            //else if (hseBase.IsHse240())
            //{
            //    return (hseBase as IHse240).ZSpeed;
            //}
            else
            {
                throw new NotImplementedException();
            }
        }
        
        public static void SetXYDistance(this IHse hseBase, double val)
        {
            if (hseBase.IsHse280())
            {
                (hseBase as IHse280).XYDistance = val;
            }
            //else if (hseBase.IsHse240())
            //{
            //    return (hseBase as IHse240).ZSpeed;
            //}
            else
            {
                throw new NotImplementedException();
            }
        }
        
        public static void SetZDistance(this IHse hseBase, double val)
        {
            if (hseBase.IsHse280())
            {
                (hseBase as IHse280).ZDistance = val;
            }
            //else if (hseBase.IsHse240())
            //{
            //    return (hseBase as IHse240).ZSpeed;
            //}
            else
            {
                throw new NotImplementedException();
            }
        }
        
        public static void SetEDistance(this IHse hseBase, double val)
        {
            if (hseBase.IsHse280())
            {
                (hseBase as IHse280).EDistance = val;
            }
            //else if (hseBase.IsHse240())
            //{
            //    return (hseBase as IHse240).ZSpeed;
            //}
            else
            {
                throw new NotImplementedException();
            }
        }

        public static void StartRefreshData(this IHse hseBase)
        {
            (hseBase as IAgitoProduct)?.StartRefreshData();
        }
    }
}
