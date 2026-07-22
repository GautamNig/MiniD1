using MiniD1.WPF.Button.Button;
using System.Diagnostics;
using System.Windows.Automation.Peers;

namespace MiniD1.WPF.Button.Automation
{
    public class MiniButtonAutomationPeer : ButtonAutomationPeer
    {
        public MiniButtonAutomationPeer(MiniButton owner)
            : base(owner)
        {
            Debug.WriteLine("MiniButtonAutomationPeer created");
        }

        protected override string GetClassNameCore()
        {
            Debug.WriteLine("GetClassNameCore");

            return "MAGAButton";
        }

        protected override AutomationControlType GetAutomationControlTypeCore()
        {
            Debug.WriteLine("GetAutomationControlTypeCore");

            return AutomationControlType.Button;
        }

        protected override string GetNameCore()
        {
            Debug.WriteLine("GetNameCore");

            return base.GetNameCore();
        }

        protected override string GetHelpTextCore()
        {
            return "MiniButton HelpText";
        }
    }
}
