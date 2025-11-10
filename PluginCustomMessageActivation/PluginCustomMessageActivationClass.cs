using Microsoft.Xrm.Sdk;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PluginCustomMessageActivation
{
    public class PluginCustomMessageActivationClass : IPlugin
    {
        public void Execute(IServiceProvider serviceProvider)
        {
            IPluginExecutionContext pluginExecutionContext = (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));
            ITracingService tracingService = (ITracingService)serviceProvider.GetService(typeof(ITracingService));
            tracingService.Trace("Stage 1");

            //para poder utilizar el organization service debemos hacer un organization factory
            IOrganizationServiceFactory organizationServiceFactory = (IOrganizationServiceFactory)serviceProvider.GetService(typeof(IOrganizationServiceFactory));
            //se crea basado en el id del usuario
            IOrganizationService organizationService = organizationServiceFactory.CreateOrganizationService(pluginExecutionContext.UserId);
            tracingService.Trace("Stage 2");
            ParameterCollection parameters = new ParameterCollection();
            parameters.Add("RequestParameter", "Hola desde mi plugin");
            tracingService.Trace("Stage 3");

            //nombre que tenga mi custom api con su prefijo 
            var request = new OrganizationRequest("cr269_myCustomApi") { 
                Parameters = parameters
            };
            tracingService.Trace("Stage 4");

            var response = organizationService.Execute(request);
            tracingService.Trace("Stage final");

            tracingService.Trace((string)response["ResponseParameter"]);
        }
    }
}
