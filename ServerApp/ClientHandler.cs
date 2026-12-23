using Common;
using Common.Communication;
using Domain;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace ServerApp
{
    public class ClientHandler
    {
        private Socket clientSocket;
        private JsonNetworkSerializer serializer;
        private bool isLoggedIn;

        public ClientHandler(Socket clientSocket)
        {
            this.clientSocket = clientSocket;
            serializer = new JsonNetworkSerializer(clientSocket);
        }

        internal void Stop()
        {
            clientSocket.Shutdown(SocketShutdown.Both);
            clientSocket.Close();
        }
        internal void Handle()
        {
            try
            {
                while (true)
                {
                    Request request = serializer.Receive<Request>();
                    Console.WriteLine($"Stigao je zahtev od klijenta: {request.Operation}");
                    Response response = ProccessRequest(request);
                    serializer.Send(response);
                    Console.WriteLine("Klijentu je poslat odgovor");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Doslo je do greske prilikom citanja zahteva");
                Console.WriteLine(ex.Message);
            }
            finally
            {
                serializer.Close();
                clientSocket.Shutdown(SocketShutdown.Both);
                clientSocket.Close();
            }
        }

      
        private Response ProccessRequest(Request request)
        {
            Response r = new Response();
            try
            {
                if (!isLoggedIn && request.Operation != Operation.Login)
                    throw new Exception("Morate biti prijavljeni.");

                switch (request.Operation)
                {
                    case Operation.Login:
                        r.Result = ServerController.Instance.Login(serializer.ReadType<Employee>(request.Argument));
                        isLoggedIn = true;
                        break;
                    case Operation.GetAllMedicalProfiles:
                        r.Result = ServerController.Instance.GetAllMedicalProfiles();
                        break;
                    case Operation.SearchUsers:
                        SearchUsersCriteria searchCriteria = serializer.ReadType<SearchUsersCriteria>(request.Argument);
                        r.Result = ServerController.Instance.SearchUsers(searchCriteria.Name, searchCriteria.MedicalProfileId);
                        break;
                    case Operation.CreateUser:
                        ServerController.Instance.AddUser(serializer.ReadType<User>(request.Argument));
                        break;
                    case Operation.GetAllUsers:
                        r.Result = ServerController.Instance.GetAllUsers();
                        break;                 
                    case Operation.UpdateUser:
                        User userToUpdate = serializer.ReadType<User>(request.Argument);
                        r.Result = ServerController.Instance.UpdateUser(userToUpdate);
                        break;
                    case Operation.DeleteUser:
                        User userToDelete = serializer.ReadType<User>(request.Argument);
                        r.Result = ServerController.Instance.DeleteUser(userToDelete);
                        break;
                    case Operation.GetAllEmployees:
                        r.Result = ServerController.Instance.GetAllEmployees();
                        break;
                    case Operation.GetAllService:
                        r.Result = ServerController.Instance.GetAllServices();
                        break;
                    case Operation.CreateReservation:
                        ServerController.Instance.CreateReservation(serializer.ReadType<Reservation>(request.Argument));
                        break;
                    case Operation.SearchReservations:
                        SearchReservationCriteria criteria = serializer.ReadType<SearchReservationCriteria>(request.Argument);
                        r.Result = ServerController.Instance.GetReservations(criteria.IdUser, criteria.IdEmployee, criteria.IdService, criteria.Status);
                        break;
                    case Operation.UpdateReservation:
                        Reservation reservationToUpdate = serializer.ReadType<Reservation>(request.Argument);
                        r.Result = ServerController.Instance.UpdateReservation(reservationToUpdate);
                        break;
                    case Operation.AddCertificate:
                        ServerController.Instance.CreateCertificate(serializer.ReadType<Certificate>(request.Argument));
                        break;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                r.ExceptionMessage = ex.Message;
            }
            return r;
        }
        internal void CloseSocket()
        {
            clientSocket.Close();
        }
    }
}
