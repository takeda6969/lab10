using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab10_kovalev_ISP_232
{
    public class Button
    {
        public event Action onClick;
        public void Click()
        {
            onClick?.Invoke();
        }
    }
}
