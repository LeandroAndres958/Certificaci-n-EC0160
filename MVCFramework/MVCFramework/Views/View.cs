using System;
using System.Collections.Generic;
using System.Text;
using MVCFramework.Models;

namespace MVCFramework.Views
{
    public abstract class View <TModel> where TModel: Model
    {
        protected TModel _model { get; }
        

        protected View(TModel model)
        {
           this._model = model;
           this._model.Changed += onModelChanged;
        }

        public  void onModelChanged(object? sender, EventArgs e)
        {
            Update();
        }

        public abstract void Update(); // actualiza el cotenido de la vista
        
    }
}
