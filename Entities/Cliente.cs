namespace ClientesApi.Entities
{
    public class Cliente
    {
        public long ClientId { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
        public string Direccion { get; set; }


        // Constructor para inicializar las propiedades
        public Cliente(string nombre, string apellido, string email, string telefono, string direccion, long clientId)
        {
            ClientId = clientId;

            Nombre = nombre;
            Apellido = apellido;
            Email = email;
            Telefono = telefono;
            Direccion = direccion;
        }
    }
}
