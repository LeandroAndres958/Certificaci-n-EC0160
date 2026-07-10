using System;
using System.Collections.Generic;
using System.Text;

namespace MVCFramework.Models
{
    public abstract class Model
    {
        public event EventHandler? Changed;

        protected void NotifyChanged()
        {
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }
}



