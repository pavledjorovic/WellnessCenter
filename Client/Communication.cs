using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using Common;
using Common.Communication;
using Domain;

namespace Client
{
    public class Communication
    {
        private static Communication _instance;
        public static Communication Instance
        {
            get
            {
                if (_instance == null) _instance = new Communication();
                return _instance;
            }
        }
        private Communication()
        {

        }
        private Socket socket;
        private JsonNetworkSerializer serializer;
        public void Connect()
        {
            socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            socket.Connect("127.0.0.1", 9999);
            serializer = new JsonNetworkSerializer(socket);

        }
        internal Response Login(Employee em)
        {
            Request req = new Request
            {
                Argument = em,
                Operation = Common.Operation.Login
            };
            serializer.Send(req);
            Response response = serializer.Receive<Response>();

            if (!string.IsNullOrEmpty(response.ExceptionMessage))
            {
                return response;
            }
            response.Result = serializer.ReadType<Employee>(response.Result);
            return response;
        }
        internal List<MedicalProfile> GetAllMedicalProfiles()
        {
            Request request = new Request
            {
                Operation = Operation.GetAllMedicalProfiles
            };
            serializer.Send(request);
            Response response = serializer.Receive<Response>();
            return serializer.ReadType<List<MedicalProfile>>(response.Result);
        }
        internal List<Domain.User> SearchUsers(string name, int? medicalProfileId)
        {
            Request request = new Request
            {
                Operation = Operation.SearchUsers,
                Argument = new SearchUsersCriteria
                {
                    Name = string.IsNullOrEmpty(name) ? null : name,
                    MedicalProfileId = medicalProfileId
                }
            };
            serializer.Send(request);
            Response response = serializer.Receive<Response>();
            if (!string.IsNullOrEmpty(response.ExceptionMessage))
                throw new Exception(response.ExceptionMessage);
            return serializer.ReadType<List<Domain.User>>(response.Result);
        }
        internal Response CreateUser(Domain.User user)
        {
            Request request = new Request
            {
                Argument = user,
                Operation = Operation.CreateUser
            };
            serializer.Send(request);

            Response response = serializer.Receive<Response>();
            if (response.ExceptionMessage != null)
            {
                throw new Exception(response.ExceptionMessage);
            }
            return response;
        }
        internal List<Domain.User> GetAllUsers()
        {
            Request request = new Request
            {
                Operation = Operation.GetAllUsers
            };
            serializer.Send(request);
            Response response = serializer.Receive<Response>();
            if (!string.IsNullOrEmpty(response.ExceptionMessage))
            {
                throw new Exception(response.ExceptionMessage);
            }
            return serializer.ReadType<List<Domain.User>>(response.Result);
        }
        internal Response UpdateUser(Domain.User user)
        {
            Request request = new Request
            {
                Argument = user,
                Operation = Operation.UpdateUser
            };
            serializer.Send(request);

            Response response = serializer.Receive<Response>();
            if (response.ExceptionMessage != null)
            {
                throw new Exception(response.ExceptionMessage);
            }
            return response;
        }
        internal Response DeleteUser(Domain.User user)
        {
            Request request = new Request
            {
                Argument = user,
                Operation = Operation.DeleteUser
            };
            serializer.Send(request);

            Response response = serializer.Receive<Response>();
            if (response.ExceptionMessage != null)
            {
                throw new Exception(response.ExceptionMessage);
            }
            return response;
        }
        internal List<Employee> GetAllEmployees()
        {
            Request request = new Request
            {
                Operation = Operation.GetAllEmployees
            };
            serializer.Send(request);
            Response response = serializer.Receive<Response>();
            if (!string.IsNullOrEmpty(response.ExceptionMessage))
            {
                throw new Exception(response.ExceptionMessage);
            }
            return serializer.ReadType<List<Domain.Employee>>(response.Result);
        }
        internal List<Service> GetAllService()
        {
            Request request = new Request
            {
                Operation = Operation.GetAllService
            };
            serializer.Send(request);
            Response response = serializer.Receive<Response>();
            if (!string.IsNullOrEmpty(response.ExceptionMessage))
            {
                throw new Exception(response.ExceptionMessage);
            }
            return serializer.ReadType<List<Domain.Service>>(response.Result);
        }
        internal Response CreateReservation(Reservation reservation)
        {
            Request request = new Request
            {
                Argument = reservation,
                Operation = Operation.CreateReservation
            };
            serializer.Send(request);

            Response response = serializer.Receive<Response>();
            if (response.ExceptionMessage != null)
            {
                throw new Exception(response.ExceptionMessage);
            }
            return response;
        }
        public List<Reservation> SearchReservations(long? idUser, int? idEmployee, int? idService, string? status)
        {
            Request request = new Request
            {
                Operation = Operation.SearchReservations,
                Argument = new SearchReservationCriteria
                {
                    IdUser = idUser,
                    IdEmployee = idEmployee,
                    IdService = idService,
                    Status = string.IsNullOrEmpty(status) ? null : status
                }
            };
            serializer.Send(request);

            Response response = serializer.Receive<Response>();
            if (!string.IsNullOrEmpty(response.ExceptionMessage))
                throw new Exception(response.ExceptionMessage);

            return serializer.ReadType<List<Reservation>>(response.Result);
        } 
        internal Response UpdateReservation(Reservation updateReservation)
        {
            if (updateReservation == null)
                throw new ArgumentNullException(nameof(updateReservation), "Reservation ne sme biti null");

            Request request = new Request
            {
                Operation = Operation.UpdateReservation,
                Argument = updateReservation
            };

            serializer.Send(request);

            Response response = serializer.Receive<Response>();

            if (!string.IsNullOrEmpty(response.ExceptionMessage))
            {
                throw new Exception(response.ExceptionMessage);
            }
            return response;
        }
        internal Response CreateCertificate(Domain.Certificate certificate)
        {
            Request request = new Request
            {
                Argument = certificate,
                Operation = Operation.AddCertificate
            };
            serializer.Send(request);

            Response response = serializer.Receive<Response>();
            if (response.ExceptionMessage != null)
            {
                throw new Exception(response.ExceptionMessage);
            }
            return response;
        }
    }
}
