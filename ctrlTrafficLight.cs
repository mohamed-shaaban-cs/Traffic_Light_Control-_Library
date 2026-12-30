
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Schema;
using System.Resources;

namespace Traffic_Light_Control__Library
{
    public partial class ctrlTrafficLight : UserControl
    {
        public enum enBoolen { False = 0,True = 1 }

        bool _CounterVisible = true;
        bool CounterVisible
        {
            get { return _CounterVisible; }
            set 
            {    
                _CounterVisible = value;
                lblTimer.Visible = _CounterVisible;
            }
        }

        public enum enLightColors { Red = 0 , Orange = 1 , Green = 2 }
        enLightColors _CurrentLightColor = enLightColors.Red;
        enLightColors previousLightColor;
        public enLightColors CurrentLightColor
        {
            get { return _CurrentLightColor; }
            set
            {
                _CurrentLightColor = value;
                switch (_CurrentLightColor)
                {
                    case enLightColors.Red:
                        picTrafficLight.Image = Properties.Resources.red;
                        lblTimer.ForeColor = Color.Red;
                        break;
                    case enLightColors.Orange:
                        picTrafficLight.Image = Properties.Resources.Orange;
                        lblTimer.ForeColor = Color.Orange;
                        break;
                    case enLightColors.Green:
                        picTrafficLight.Image = Properties.Resources.Green;
                        lblTimer.ForeColor = Color.Green;
                        break;

                    default:
                        picTrafficLight.Image = Properties.Resources.red;
                        lblTimer.ForeColor = Color.Red;
                        break;
                }
            }
        }
        

        int _RedTime = 10;
        int _OrangeTime = 3;
        int _GreenTime = 10;
        int _CurrentCountDownValue;

        public int RedTime { get { return _RedTime; } set { _RedTime = value; } }

        public int OrangeTime { get { return _OrangeTime; } set { _OrangeTime = value; } }

        public int GreenTime { get { return _GreenTime; } set { _GreenTime = value; } }

        public class TrafficLightEventArgs : EventArgs
        {
            public enLightColors CurentLight { get; }
            public int LightDuration {  get; }

            public int CurrentCountDownValue;

            public TrafficLightEventArgs(enLightColors curentLight, int lightDuration , int currentCountDownValue)
            {
                CurentLight = curentLight;
                LightDuration = lightDuration;
                CurrentCountDownValue = currentCountDownValue;
            }
        }


        //Eventes Lights Changed
        public event EventHandler<TrafficLightEventArgs> RedLightOn;
        public event EventHandler<TrafficLightEventArgs> OrangeLightOn;
        public event EventHandler<TrafficLightEventArgs> GreenLightOn;

        public event EventHandler<TrafficLightEventArgs> NumberOfScoundRealTime;

        TrafficLightEventArgs GetDefultNewtrafficLightEventArgs()
        {
            return new TrafficLightEventArgs(_CurrentLightColor, GetCurrentLightDuration(), _CurrentCountDownValue);
        }
        protected virtual void RaiseRedLightOn()
        {
            RaiseRedLightOn(GetDefultNewtrafficLightEventArgs());
        }
        protected virtual void RaiseRedLightOn(TrafficLightEventArgs e)
        {
            RedLightOn?.Invoke(this, e);
        }

        protected virtual void RaiseOrangeLightOn()
        {
            RaiseOrangeLightOn(GetDefultNewtrafficLightEventArgs());
        }
        protected virtual void RaiseOrangeLightOn(TrafficLightEventArgs e)
        {
            OrangeLightOn?.Invoke(this, e);
        }

        protected virtual void RaiseGreenLightOn()
        {
            RaiseGreenLightOn(GetDefultNewtrafficLightEventArgs());
        }
        protected virtual void RaiseGreenLightOn(TrafficLightEventArgs e)
        {
            GreenLightOn?.Invoke(this, e);
        }


        protected virtual void RaiseNumberOfScoundRealTime()
        {
            RaiseNumberOfScoundRealTime(GetDefultNewtrafficLightEventArgs());
        }
        protected virtual void RaiseNumberOfScoundRealTime(TrafficLightEventArgs e)
        {
            NumberOfScoundRealTime?.Invoke(this, e);
        }



        public ctrlTrafficLight()
        {
            InitializeComponent();  
            picTrafficLight.Image = Properties.Resources.red;
        }

        public int GetCurrentLightDuration()
        {
            switch (_CurrentLightColor)
            {
                case enLightColors.Red:
                    return RedTime;
                case enLightColors.Orange:
                    return OrangeTime;
                case enLightColors.Green: 
                    return GreenTime;
                default: 
                    return RedTime;
            }
        }
        public void Start()
        {
            _CurrentCountDownValue = GetCurrentLightDuration();
            timer.Start();
        }
        public  void Stop()
        {
            timer.Stop();
        }

        void ChangeTrafficLight()
        {
            switch (_CurrentLightColor)
            {
                case enLightColors.Red:
                    previousLightColor = enLightColors.Red;

                    CurrentLightColor = enLightColors.Orange;

                    //Raize Orange Light Enabled Event.
                    RaiseOrangeLightOn();

                    _CurrentCountDownValue = OrangeTime;
                    break;

                case enLightColors.Orange:

                    if (previousLightColor == enLightColors.Red)
                    {


                        CurrentLightColor = enLightColors.Green;
                        _CurrentCountDownValue = GreenTime;

                        //Raize Green Light Enabled Event.
                        RaiseGreenLightOn();
                    }
                    else
                    {


                        CurrentLightColor = enLightColors.Red;
                        _CurrentCountDownValue = RedTime;

                        //Raize Red Light Enabled Event.
                        RaiseRedLightOn();
                    }

                    previousLightColor = enLightColors.Orange;

                    break;

                case enLightColors.Green:

                    previousLightColor = enLightColors.Green;

                    CurrentLightColor = enLightColors.Orange;

                    _CurrentCountDownValue = OrangeTime;

                    //Raize Orange Light Enabled Event.
                    RaiseOrangeLightOn();


                    break;

            }

        }
        
        
        private void timer_Tick(object sender, EventArgs e)
        {
            lblTimer.Text = _CurrentCountDownValue.ToString();

            //Raize Number Scounds now.
            RaiseNumberOfScoundRealTime();

            if (_CurrentCountDownValue == 0)
            {
                ChangeTrafficLight();
            }
            else
            { 
                _CurrentCountDownValue--;
                
            }
        }

    }
}
