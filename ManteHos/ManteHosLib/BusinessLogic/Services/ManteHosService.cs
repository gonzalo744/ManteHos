using System;
using System.Collections.Generic;
using System.Linq;
using ManteHos.Entities;
using ManteHos.Persistence;

namespace ManteHos.Services
{
    public class ManteHosService : IManteHosService
    {
        private readonly IDAL dal;
        private Employee loggedEmployee;

        public ManteHosService(IDAL dal)
        {
            this.dal = dal;
        }

        //para gestionar los permisos en la app
        public Employee GetLoggedEmployee()
        {
            return loggedEmployee;
        }

        public void RemoveAllData()
        {
            dal.RemoveAllData();
        }

        public void Commit()
        {
            dal.Commit();
        }

        public void DBInitialization()
        {
            if (dal.GetAll<Employee>().Any()) return;

            RemoveAllData();

            // Datos iniciales
            Head head = new Head("Ibañez", "h1", "h1");
            AddPerson(head);
            Master tfmotu = new Master("Bárcenas", "m1", "m1");
            AddPerson(tfmotu);
            Master master2 = new Master("He-Man", "m2", "m2");
            AddPerson(master2);
            Master master3 = new Master("Picasso", "m3", "m3");
            AddPerson(master3);
            Operator op1 = new Operator("Pepe Gotera", "o1", "o1", Shift.Morning);
            AddPerson(op1);
            Operator op2 = new Operator("Otilio", "o2", "o2", Shift.Morning);
            AddPerson(op2);
            Operator op3 = new Operator("Rompetechos", "o3", "o3", Shift.Night);
            AddPerson(op3); // Operario Turno Noche

            Employee empleado1 = new Employee("Sacarino", "e1", "e1");
            AddPerson(empleado1);
            Employee empleado2 = new Employee("Pepe García", "e2", "e2");
            AddPerson(empleado2);

            Area a1 = new Area("Mecánica", tfmotu);
            AddArea(a1);
            Area a2 = new Area("Electricidad", master2);
            AddArea(a2);
            Area a3 = new Area("Pintura", master3);
            AddArea(a3);

            Part p1 = new Part("Esc50", 5, "Placa de escayola para techo", 1, "Placa de 50x30cms", 5);
            AddPart(p1);
            Part p2 = new Part("TM8", 3000, "Tornillo métrica 8", 100, "Tornillo", 0.01F);
            AddPart(p2);
            Part p3 = new Part("ClimaEst", 4, "Cristal Climalit de ventana estándar", 0, "Cristal 75x100cms", 200);
            AddPart(p3);
        }

        public void AddPerson(Employee person)
        {
            if (dal.GetById<Employee>(person.Id) == null)
            {
                dal.Insert<Employee>(person);
                dal.Commit();
            }
            else throw new ServiceException("Person with Id " + person.Id + " already exists.");
        }

        public void AddArea(Area area)
        {
            if (!dal.GetWhere<Area>(x => x.Name == area.Name).Any())
            {
                dal.Insert<Area>(area);
                dal.Commit();
            }
            else throw new ServiceException("Area with Name " + area.Name + " already exists.");
        }

        public void AddPart(Part part)
        {
            if (!dal.GetWhere<Part>(x => x.Description == part.Description).Any())
            {
                dal.Insert<Part>(part);
                dal.Commit();
            }
            else throw new ServiceException("Part with Description " + part.Description + " already exists.");
        }

        public void Login(string id, string password)
        {
            Employee e = dal.GetById<Employee>(id);
            if (e == null) throw new ServiceException("Usuario no encontrado.");
            if (password != e.Password) throw new ServiceException("Contraseña incorrecta");
            else
            {
                loggedEmployee = e;
            }
        }

        public void Logout()
        {
            loggedEmployee = null;
        }

        public Incident Incidencia_id(int id)
        {
            return dal.GetById<Incident>(id);
        }

        public void addReportIncident(string department, string description, DateTime reportDate)
        {
            if (loggedEmployee == null) throw new ServiceException("Debe iniciar sesión.");
            Incident incident = new Incident(department, description, reportDate, loggedEmployee);
            incident.Status = Status.Created;
            dal.Insert<Incident>(incident);
            dal.Commit();
        }

        public IList<Incident> reviewIncident(Status estado)
        {
            if (loggedEmployee == null) throw new ServiceException("Debe iniciar sesión.");

            // Solo head puede acceder a reviewIncident
            if (!(loggedEmployee is Head))
                throw new ServiceException("No tiene los permisos necesarios (Solo Jefes).");

            List<Incident> incidencias = new List<Incident>();

            foreach (Incident i in dal.GetWhere<Incident>(i => i.Status == estado))
            {
                incidencias.Add(i);
            }
            return incidencias;
        }

        public void acceptIncident(int incidentId, Area area, Priority priority)
        {
            //solo head pueden aceptar/asignar area
            if (!(loggedEmployee is Head))
                throw new ServiceException("Permisos insuficientes.");

            Incident incident = dal.GetById<Incident>(incidentId);
            if (incident == null) throw new ServiceException("Incidencia no encontrada.");

            Area area_byId = dal.GetById<Area>(area.Id);
            if (area == null) throw new ServiceException("Área no encontrada.");

            incident.Status = Status.Accepted;
            incident.Area = area_byId;
            incident.Priority = priority;

            dal.Commit();
        }

        public void rejectIncident(int incidentId, string reason)
        {
            if (!(loggedEmployee is Head)) throw new ServiceException("Permisos insuficientes.");

            Incident incident = dal.GetById<Incident>(incidentId);
            if (incident == null) throw new ServiceException("Incidencia no encontrada.");

            if (string.IsNullOrWhiteSpace(reason)) throw new ServiceException("¿Por qué ha rechazado la propuesta?");
            incident.Status = Status.Rejected;
            incident.RejectionReason = reason;
            dal.Commit();
        }

        public IEnumerable<Incident> GetIncidentsForMasterArea()
        {
            if (!(loggedEmployee is Master master)) throw new ServiceException("Solo un Maestro puede realizar esta acción.");

            Area masterArea = dal.GetWhere<Area>(a => a.Master.Id == master.Id).FirstOrDefault();

            if (masterArea == null) return new List<Incident>();

            return dal.GetWhere<Incident>(i => i.Area.Id == masterArea.Id &&
                                             (i.Status == Status.Accepted || i.Status == Status.InProgress));
        }

        public IEnumerable<Operator> GetOperatorsAvailable()
        {
            return dal.GetAll<Operator>();
        }

        public void AssignOperatorToIncident(int incidentId, string operatorId)
        {
            if (!(loggedEmployee is Master)) throw new ServiceException("Permisos insuficientes.");

            Incident incident = dal.GetById<Incident>(incidentId);
            if (incident == null) throw new ServiceException("Incidencia no encontrada.");

            Operator op = dal.GetById<Operator>(operatorId);
            if (op == null) throw new ServiceException("Operario no encontrado.");

            if (incident.WorkOrder == null)
            {
                WorkOrder newOrder = new WorkOrder(DateTime.Now, incident);
                dal.Insert<WorkOrder>(newOrder);
                incident.WorkOrder = newOrder;
                incident.Status = Status.InProgress;
                newOrder.AddOperator(op);
            }
            else
            {
                incident.WorkOrder.AddOperator(op);
            }
            dal.Commit();
        }

        public IEnumerable<WorkOrder> GetWorkOrdersForLoggedOperator()
        {
            if (!(loggedEmployee is Operator op)) throw new ServiceException("Acceso denegado. Solo para Operarios.");
            return dal.GetWhere<WorkOrder>(wo => wo.EndDate == null && wo.Operators.Any(o => o.Id == op.Id));
        }

        public IEnumerable<Area> GetAllAreas()
        {
            return dal.GetAll<Area>();
        }

        public IEnumerable<Part> GetAllParts()
        {
            return dal.GetAll<Part>();
        }

        public void CloseWorkOrder(int workOrderId, string report, List<(int quantity, string partCode)> usedParts)
        {
            if (!(loggedEmployee is Operator)) throw new ServiceException("Acceso denegado.");

            WorkOrder wo = dal.GetById<WorkOrder>(workOrderId);
            if (wo == null) throw new ServiceException("Orden no encontrada.");

            wo.EndDate = DateTime.Now;
            wo.RepairReport = report;

            if (wo.Incident != null)
            {
                wo.Incident.Status = Status.Completed;
            }

            if (usedParts != null)
            {
                foreach (var item in usedParts)
                {
                    Part part = dal.GetWhere<Part>(p => p.Code == item.partCode).FirstOrDefault();
                    if (part != null)
                    {
                        wo.AddUsedPart(item.quantity, part);
                    }
                }
            }
            dal.Commit();
        }
    }
}

