using System;
using System.Collections.Generic;
using System.Text;
using MVCFramework.Models;

namespace MVCFramework.Controllers
{
    public abstract class Controller <TModel> where TModel : Model
    {
        protected TModel _model { get; }

        protected Controller(TModel model)
        {
            this._model = model;
        }
    }


}
