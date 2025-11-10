using Microsoft.Xrm.Sdk;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PluginCustomMessage
{
    public class PluginCustomMessageClass : IPlugin
    {
        public void Execute(IServiceProvider serviceProvider)
        {
            IPluginExecutionContext pluginExecutionContext = (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));
            //este será el valor que configuro en los request parameters   de mi custom message
            string requestParameter = (string)pluginExecutionContext.InputParameters["RequestParameter"];
            string valorModificado = requestParameter + DateTime.Now.ToString();

            //este será el valor que configuro en los response parameters de mi custom message
            pluginExecutionContext.OutputParameters["ResponseParameter"] = valorModificado;
            //debemos compilarlo y hacer el registro como antes
        }
    }
}
