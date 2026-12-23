using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;
using SystemOperations;


namespace ServerApp
{
    public class ServerController
    {
        private static ServerController instance;
        public static ServerController Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new ServerController();
                }
                return instance;
            }
        }
        private ServerController()
        {
        }
      
        public Employee Login(Employee em)
        {
            LoginSO so = new LoginSO(em);
            so.ExecuteOperation();
            return so.Result;
        }
        public List<MedicalProfile> GetAllMedicalProfiles()
        {
            GetAllMedicalProfilesSO so = new GetAllMedicalProfilesSO();
            so.ExecuteOperation();
            return so.Result;
        }
        public void AddUser(User user)
        {
            AddUserSO so = new AddUserSO(user);
            so.ExecuteOperation();
        }
        public List<User> GetAllUsers()
        {
            GetAllUsersSO so = new GetAllUsersSO();
            so.ExecuteOperation();
            return so.Result;
        }
        public List<User> SearchUsers(string name, int? medicalProfileId)
        {
            SearchUsersSO so = new SearchUsersSO(name, medicalProfileId);
            so.ExecuteOperation();
            return so.Result;
        }
        public User UpdateUser(User user)
        {
            UpdateUserSO so = new UpdateUserSO(user);
            so.ExecuteOperation();
            return so.Result;
        }
        public User DeleteUser(User user)
        {
            DeleteUserSO so = new DeleteUserSO(user);
            so.ExecuteOperation();
            return so.Result;
        }

        public List<Employee> GetAllEmployees()
        {
            GetAllEmployeesSO so = new GetAllEmployeesSO();
            so.ExecuteOperation();
            return so.Result;
        }
        public List<Service> GetAllServices()
        {
            GetAllServicesSO so = new GetAllServicesSO();
            so.ExecuteOperation();
            return so.Result;
        }
        public void CreateReservation(Reservation reservation)
        {
            CreateReservationSO so = new CreateReservationSO(reservation);
            so.ExecuteOperation();
        }

        public List<Reservation> GetReservations(long? idUser, int? idEmployee, int? idService, string? status)
        {
            SearchReservationsSO so = new SearchReservationsSO(idUser, idEmployee, idService, status);
            so.ExecuteOperation();
            return so.Result;
        }       
        public Reservation UpdateReservation(Reservation reservation)
        {
            UpdateReservationSO so = new UpdateReservationSO(reservation);
            so.ExecuteOperation();
            return so.Result;
        }
        public void CreateCertificate(Certificate certificate)
        {
            CreateCertificateSO so = new CreateCertificateSO(certificate);
            so.ExecuteOperation();
        }
    }
}
