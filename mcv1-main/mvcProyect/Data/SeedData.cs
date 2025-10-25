using mvcProyect.Models;

namespace mvcProyect.Data
{
    public static class SeedData
    {
        public static void Initialize(ArtesaniasDBContext context)
        {
            // Asegurarse de que la base de datos esté creada
            context.Database.EnsureCreated();

            // Si ya existen productos, asumimos que ya está inicializado
            if (context.Productos.Any())
                return;

            // ====== Productos de ejemplo ======
            var productos = new List<ProductoModel>
            {
                new ProductoModel
                {
                    Nombre = "Artesanía de Madera",
                    Descripcion = "Figura tallada a mano en madera de roble",
                    Precio = 120.50m,
                    Stock = 10
                },
                new ProductoModel
                {
                    Nombre = "Jarrón de Cerámica",
                    Descripcion = "Jarrón artesanal pintado a mano",
                    Precio = 85.75m,
                    Stock = 15
                },
                new ProductoModel
                {
                    Nombre = "Pulsera de Cuero",
                    Descripcion = "Pulsera artesanal hecha con cuero genuino",
                    Precio = 45.00m,
                    Stock = 20
                }
            };

            // ====== Clientes de ejemplo ======
            var clientes = new List<ClienteModel>
            {
                new ClienteModel
                {
                    Nombre = "Juan Pérez",
                    Email = "juan@example.com",
                    Telefono = "555-1234",
                    Direccion = "Av. Central 123"
                },
                new ClienteModel
                {
                    Nombre = "María López",
                    Email = "maria@example.com",
                    Telefono = "555-5678",
                    Direccion = "Calle Sur 456"
                }
            };

            // Agregar los datos a la base de datos
            context.Productos.AddRange(productos);
            context.Clientes.AddRange(clientes);

            // Guardar los cambios
            context.SaveChanges();
        }
    }
}
