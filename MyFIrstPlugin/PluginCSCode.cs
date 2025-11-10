using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Extensions;
using Microsoft.Xrm.Sdk.Messages;
using Microsoft.Xrm.Sdk.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;

namespace MyFIrstPlugin
{
    public class PluginCSCode : IPlugin
    {

        #region Primer parte de explicación del execute
        //El service provider, este basicamente es el proveedor principal
        /*
         Este me permite:
        cancelar el evento
        mostrar un mensaje
        lanzar una exception
        me permite hacer cambios a la data
        y poder correr sobre actions
         */
        //public void Execute(IServiceProvider serviceProvider)
        //{
        //    //el servicio es el que tiene el context y debo castearlo a mi tipo
        //    IPluginExecutionContext pluginExecutionContext = (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));

        //    ITracingService tracingService = (ITracingService)serviceProvider.GetService(typeof(ITracingService));
        //    tracingService.Trace("Stage 1");
        //    if (pluginExecutionContext.InputParameters.ContainsKey("Target"))
        //    {
        //        // el InvalidPluginExecutionException me permite que lo tome el log correctamente para poder trackearlo o y pueda lanzar el mensaje de error en el front
        //        throw new InvalidPluginExecutionException("target invalido, no existe");
        //    }
        //    try
        //    {
        //        //ahora con el contexto puedo:
        //        //pluginExecutionContext.Stage obtiene el paso o stage del actual pipeline;
        //        //pluginExecutionContext.ParentContext // referencia a algun otro plugin que corra la operacion
        //        // pluginExecutionContext.InputParameters // estos parametros serán las operaciones que corran este trigger
        //        // en este caso el target es el objetivo que tiene este plugin, alcanzar la entidad que le van a realizar una operación
        //        var entity = (Entity)pluginExecutionContext.InputParameters["Target"];

        //        //podemos obtener las preimagen(PreEntityImages) o postimagen (PostEntityImages) del context, este será un array y será un entity
        //        // lo buscamos por el nombre que le dimos 
        //        //de igual manera muy probable hay que validar de que exista y demás 
        //        var preimageEntity = pluginExecutionContext.PreEntityImages["PreImagesAccount"];
        //        // ya aquí lo puedo utilizar como guste
        //        var preValueFax = (string)preimageEntity["fax"];
        //        //validar primero que exista la key en la entidad
        //        if (entity.Attributes.ContainsKey("address1_line3"))
        //        {
        //            tracingService.Trace("Stage {0}", "2");
        //            //obtenemos un campo que requiero, en este caso por su nombre lógico
        //            var strAddresline3 = (string)entity["address1_line3"];
        //            tracingService.Trace("Stage {0}", "3");




        //            entity["address1_line3"] = "La nueva info pasando por el plugin es:" + strAddresline3;

        //            tracingService.Trace("Stage {0}", "4");
        //        }
        //        else
        //        {
        //            tracingService.Trace("Stage {0}", "cuando no viene el dato");
        //            entity["address1_line3"] = "este es el dato por defecto cuando no viene";
        //        }


        //        /*Otros métodos utilizados*/
        //        //InputParameters : Principal
        //        //OutputParameters : son valores de salida de la operacion y solo pueden ser utilizados en postoperation
        //        //shared variables, variables que se ocupen compartir entre stages
        //        /*
        //        *   pluginExecutionContext.SharedVariables.Add("valor", entity);
        //            object valorDevuelto;
        //            //principalmente para saber si el get value funciona
        //            var isGetValueValid = pluginExecutionContext.SharedVariables.TryGetValue("valor", out valorDevuelto);
        //         */


        //    }
        //    catch (Exception ex)
        //    {
        //        tracingService.Trace("Stage catch", ex.Message);
        //        // el InvalidPluginExecutionException me permite que lo tome el log correctamente para poder trackearlo y pueda lanzar el mensaje de error en el front
        //        throw new InvalidPluginExecutionException(String.Format("ha ocurrido un error {0}", ex.Message));
        //    }



        //}
        #endregion
        //El service provider, este basicamente es el proveedor principal
        /*
         Este me permite:
        cancelar el evento
        mostrar un mensaje
        lanzar una exception
        me permite hacer cambios a la data
        y poder correr sobre actions
         */
        public void Execute(IServiceProvider serviceProvider)
        {
            //el servicio es el que tiene el context y debo castearlo a mi tipo
            IPluginExecutionContext pluginExecutionContext = (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));

            ITracingService tracingService = (ITracingService)serviceProvider.GetService(typeof(ITracingService));

            //para poder utilizar el organization service debemos hacer un organization factory
            IOrganizationServiceFactory organizationServiceFactory = (IOrganizationServiceFactory)serviceProvider.GetService(typeof(IOrganizationServiceFactory));
            //se crea basado en el id del usuario
            IOrganizationService organizationService = organizationServiceFactory.CreateOrganizationService(pluginExecutionContext.UserId);

            tracingService.Trace("Stage 1");
            if (pluginExecutionContext.InputParameters.ContainsKey("Target"))
            {
                // el InvalidPluginExecutionException me permite que lo tome el log correctamente para poder trackearlo o y pueda lanzar el mensaje de error en el front
                throw new InvalidPluginExecutionException("target invalido, no existe");
            }

            try
            {
                var entityAccount = (Entity)pluginExecutionContext.InputParameters["target"];

                #region insert
                var actualValueFax = entityAccount.Contains("fax") ? (string)entityAccount["fax"] : "(empty)";
                var valueNewFaxCopy = actualValueFax + "(Copy)";

                var actualValueName = (string)entityAccount["name"];
                var valueNewNameCopy = actualValueName + "(Copy)";

                //para crear un valor, un row nuevo debemos llamar a que tabla voy a cargarle
                //el entity a como puede ser la tabla, también en este caso un registro, como puedo ir a guardar a esa tabla
                var newAccountRow = new Entity("cr269_accountcopy");
                newAccountRow["cr269_name"] = valueNewNameCopy;
                newAccountRow["cr269_fax"] = valueNewFaxCopy;
                // para ir a guardar hay dos cosas, una el response y la otra la respuesta del servicio, este me genera un GUID
                //este va a ir a guardarme el objeto nuevo basado en el nombre de la tabla que le pasé y devolverme el GUID
                //var dataResponseCreate = organizationService.Create(newAccountRow); ******* este código es real
                // el Create tiene por dentro un CreateRequest y un CreateResponse
                // CreateRequest --> es para ir a generar , CreateResponse respuesta una vez generado


                // también podemos separar ambas, en caso de que tengamos reglas de duplicados o un caso adicional que se ocupe separar y hacer comprobaciones
                // no es la mejor manera pero está la opción

                //se puede hacer con:
                //CreateRequest me generará la petición
                var request = new CreateRequest()
                {
                    Target = entityAccount,
                };
                //execute hará que se ejecuté y me retorne el valor GUID
                var response = (CreateResponse)organizationService.Execute(request);
                var dataResponseCreate = response.id;
                #endregion

                #region update
                ////Update
                //// para el update lo más recomendable es obtener la entidad el entity actuará como consulta hacía el dataverse, crear una nueva variable con la copia del objeto y ir a modificar los datos que ocupo
                ////update
                ////el entity tiene sobrecargas como el keyAttributes 
                //var existingAccountCopy = new Entity("cr269_accountcopy", dataResponseCreate);
                //var updateAccountCopy = new Entity("cr269_accountcopy");
                //updateAccountCopy.Id = existingAccountCopy.Id;
                //updateAccountCopy["cr269_fax"] = "765 - 4322 nuevo dato";
                ////dato importante es que apesar de yo no pasarle el nombre el lo sabe, entonces puedo solo modificar lo que ocupo
                //organizationService.Update(updateAccountCopy);
                #endregion


                #region delete
                //Delete
                //organizationService.Delete("cr269_accountcopy", dataResponseCreate);
                #endregion

                #region retrieve y retrieve por key

                //Retrieve conociendo el GUID de la entidad
                //el retrieve tiene un columnSet para saber que datos quiero traer, este actua como el select, con el true puedo traer todos los campos incluyendo los generados de dataverse
                // primer parametro actual como from, where, select
                //var retrieveEntity = organizationService.Retrieve("cr269_accountcopy", dataResponseCreate, new ColumnSet("cr269_fax", "cr269_name")); *******este código es real
                //el anterior permite ejecutar y obtener la data, también lo podemos separar, punto importante es que solo funciona con el GUID, no tiene sobrecargas para utilizar
                //el key, para ello debemos hacer un RetrieveRequest y un RetrieveResponse 

                //Retrieve usando un key 
                //// para el caso de hacer uso de un key, debemos primero crearlo en nuestra tabla, este es como un indexador, es único y permite obtener la info, punto
                ////en caso de no tenerlo no funcionará y dará un error de exception
                ////punto importante es que las consultas, incluyen el primary key, y valores no nulos, en caso de un valor nulo este me dará error cuando trate de consultarlo
                //RetrieveRequest retrieveRequest = new RetrieveRequest()
                //{
                //    ColumnSet = new ColumnSet("fax", "name"),
                //    Target = new EntityReference("account", "name", "My Account 11")
                //};
                //// new EntityReference("account", "name", "My Account 11")
                //// 1° nombre de tabla, 2° nombre del campo, aunque se le haya colacado a la key name este debe tener el nombre del campo, en este caso key,  3° valor a buscar
                //var responseRetrieve = (RetrieveResponse)organizationService.Execute(retrieveRequest);
                //var entityBackResponse = responseRetrieve.Entity;


                //hacer el retrieve en caso de que tenga más de una key
                //var keyAttributeCollection = new KeyAttributeCollection();
                //keyAttributeCollection.Add("name", "My Account 11");
                //RetrieveRequest retrieveRequest = new RetrieveRequest()
                //{
                //    ColumnSet = new ColumnSet("fax", "name"),
                //    Target = new EntityReference("account", keyAttributeCollection)
                //};
                //var responseRetrieve = (RetrieveResponse)organizationService.Execute(retrieveRequest);
                //var entityBackResponse = responseRetrieve.Entity;

                #endregion
                #region retrieve multiple

                //// retrieve multiple para más de un dato
                //// debemos crear varias expresiones para traer la data
                ////ConditionExpression - me dice que voy a tener de condiciones 
                ////FilterExpression - combinacion de mis condiciones, este contrenda mis ConditionExpression
                ////QueryExpression - aquí definimos las ColumnSet que ocupo, tambien define mi tabla

                //// RetrieveMultiple
                //// ConditionExpression
                ////creo mi condición
                //ConditionExpression vCond = new ConditionExpression(); 
                //vCond.AttributeName = "name";
                //vCond.Operator = ConditionOperator.BeginsWith;
                //vCond.Values.Add("My Account");

                //// FilterExpression contains ConditionExpression
                ////se la agrego a mi filter
                //FilterExpression vFilt = new FilterExpression(); vFilt.Conditions.Add(vCond);

                ////QueryExpression ColumnSet, Table QueryExpression
                //QueryExpression vQuery = new QueryExpression("account");
                ////puedo trear de una en una o todas con el true
                //// vQuery.ColumnSet.AddColumns("name","otra");
                //vQuery.ColumnSet.AllColumns = true;
                //vQuery.Criteria.AddFilter(vFilt);

                //EntityCollection vResult = organizationService.RetrieveMultiple(vQuery);
                //foreach (var oneResult in vResult.Entities)
                //{
                //    string nameItem = "empty";
                //    if (oneResult.Attributes.Contains("name"))
                //    {
                //        nameItem = (string)oneResult["name"];
                //    }


                //    string faxItem = "fax empty";
                //    if (oneResult.Attributes.Contains("fax"))
                //    {
                //        faxItem = (string)oneResult["fax"];
                //    }
                //}

                #endregion

                #region upsert
                //// combina el insert y el update, en caso de ya existir el valor lo actualiza sino lo agrega
                ////en este caso como no conozco en teoría el id/guid de mi dato, se crea un key para buscarlo por el key que ocupo
                //// con ponerle el nombre el tiene dos opciones
                //// si lo encuentra genial es porque ya existe me da la info y va a actualizar, no existe entonces es como un nuevo item vamo a crear
                //var upsertAccount = new Entity("cr269_accountcopy", "cr269_name", "mi valor para que busque el similar de nombre");

                //upsertAccount["cr269_fax"] = "este será mi valor para fax";

                ////debemos crear un UpsertRequest y obtener el UpsertResponse

                //UpsertRequest upsertRequest = new UpsertRequest()
                //{
                //    Target = entityAccount,
                //};

                //var upsertResponse = (UpsertResponse)organizationService.Execute(upsertRequest);

                ////punto importante RecordCreated me indica si se creó o se fue a actualizar
                //if (upsertResponse.RecordCreated)
                //{
                //    tracingService.Trace("valor creado");
                //}
                //else
                //{
                //    tracingService.Trace("valor actualizado");
                //}
                #endregion


                #region controlar concurrency con el update
                ////para manejar la concurrencia debemos separar el update y convertirlo en un UpdateRequest
                //// un punto importante a este punto es que si ocupo cosas más avanzadas de config, el separarlo es la mejor opción
                //var existingAccountCopy = new Entity("cr269_accountcopy", dataResponseCreate);
                //var updateAccountCopy = new Entity("cr269_accountcopy");
                //updateAccountCopy.Id = existingAccountCopy.Id;
                //updateAccountCopy["cr269_fax"] = "765 - 4322 nuevo dato";
                ////dato importante es que apesar de yo no pasarle el nombre el lo sabe, entonces puedo solo modificar lo que ocupo

                ////para controlar debemos agregar el ConcurrencyBehavior
                ///**
                // * ConcurrencyBehavior.Default : principalmente la computadora lo decide
                // * ConcurrencyBehavior.IfRowVersionMatches : principalmente si tienen la misma versión del RowVersion lo deja escribir, en caso contrario tirará error y no continuara
                // * ConcurrencyBehavior.AlwaysOverwrite : siempre borra o actualiza
                // */
                ////trabajar el  IfRowVersionMatches 
                ////este se utiliza principalmente para casos en que dos usuarios al mismo tiempo buscan actualizar un registro 
                ////puede pasar que uno tenia info vieja y pueda hacer alguna accion, para ello el que tenga la version vieja cancela la acción llamado en DB como: Optimistic Concurrency Behaviour
                ////para ello debemos colocarle al entity el RowVersion
                ////al que voy a ir a actualizar con respecto al de la consulta
                //updateAccountCopy.RowVersion = existingAccountCopy.RowVersion;
                //var updateRequest = new UpdateRequest()
                //{
                //    Target = entityAccount,
                //    ConcurrencyBehavior = ConcurrencyBehavior.IfRowVersionMatches
                //};
                ////se puede o no se puede guardar no es necesario
                //var updateResponse = (UpdateResponse)organizationService.Execute(updateRequest);
                #endregion




            }
            catch (Exception ex)
            {
                tracingService.Trace("Stage catch", ex.Message);
                // el InvalidPluginExecutionException me permite que lo tome el log correctamente para poder trackearlo y pueda lanzar el mensaje de error en el front
                throw new InvalidPluginExecutionException(String.Format("ha ocurrido un error {0}", ex.Message));
            }



}
    }
}
