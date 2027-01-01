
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

        #region Change Traffic Light Images

        private Image _RedImage = Properties.Resources.red;
        [Category("Traffic Light Images")]
        public Image RedImage
        {
            get { return _RedImage; }
            set
            {
                _RedImage = value ?? Properties.Resources.red;
                if (_CurrentLightColor == enLightColors.Red)
                    picTrafficLight.Image = _RedImage;
            }
        }

        private Image _OrangeImage = Properties.Resources.Orange;
        [Category("Traffic Light Images")]
        public Image OrangeImage
        {
            get { return _OrangeImage; }
            set
            {
                _OrangeImage = value ?? Properties.Resources.Orange;
                if (_CurrentLightColor == enLightColors.Orange)
                    picTrafficLight.Image = _OrangeImage;
            }
        }

        private Image _GreenImage = Properties.Resources.Green;
        [Category("Traffic Light Images")]
        public Image GreenImage
        {
            get { return _GreenImage; }
            set
            {
                _GreenImage = value ?? Properties.Resources.Green;
                if (_CurrentLightColor == enLightColors.Green)
                    picTrafficLight.Image = _GreenImage;
            }
        }
        
        [Category("Traffic Light Images")]
        public PictureBoxSizeMode SizeMode
        {
            get { return picTrafficLight.SizeMode; }
            set
            {
                picTrafficLight.SizeMode = value;
            }
        }

        #endregion

        bool _CounterVisible = true;
        public bool CounterVisible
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
                        picTrafficLight.Image = _RedImage;
                        lblTimer.ForeColor = Color.Red;
                        break;
                    case enLightColors.Orange:
                        picTrafficLight.Image = _OrangeImage;
                        lblTimer.ForeColor = Color.Orange;
                        break;
                    case enLightColors.Green:
                        picTrafficLight.Image = _GreenImage;
                        lblTimer.ForeColor = Color.Green;
                        break;

                    default:
                        picTrafficLight.Image = _RedImage;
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

#region Eventes Lights Changed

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

        #endregion

        public ctrlTrafficLight()
        {
            InitializeComponent();  
          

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
