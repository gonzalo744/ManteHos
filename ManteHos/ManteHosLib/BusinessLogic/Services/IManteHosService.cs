using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ManteHos.Entities;


namespace ManteHos.Services
{
    public interface IManteHosService
    {
        void RemoveAllData();
        void Commit();

        // Necesario para la inicialización de la BD
        void DBInitialization();

        //
        // A partir de aquí los necesarios para los CU solicitados
        //
        void Login(string id, string password);
        void Logout();
        void addReportIncident(string department, string description, DateTime reportDate);
        IList<Incident> reviewIncident(Status status);
        void acceptIncident(int incidentId, Area area, Priority priority);
        void rejectIncident(int incidentId, string reason);
        IEnumerable<Incident> GetIncidentsForMasterArea();
        IEnumerable<Operator> GetOperatorsAvailable();
        void AssignOperatorToIncident(int incidentId, string operatorId);
        IEnumerable<WorkOrder> GetWorkOrdersForLoggedOperator();
        IEnumerable<Part> GetAllParts();
        void CloseWorkOrder(int workOrderId, string report, List<(int quantity, string partCode)> usedParts);
        IEnumerable<Area> GetAllAreas();
        Incident Incidencia_id(int id);
        Employee GetLoggedEmployee();
    }
}
