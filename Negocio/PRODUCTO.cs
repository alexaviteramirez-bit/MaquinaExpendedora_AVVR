using System;

namespace MaquinaExpendedora_AVVR.Negocio
{
    internal class PRODUCTO
    {
        private string nombre;
        private double precio;
        private int inventario;

        public PRODUCTO(string nombreInicial, double precioInicial, int inventarioInicial)
        {
            nombre = nombreInicial;
            precio = precioInicial;
            inventario = inventarioInicial;
        }

        public string ObtenerNombre()
        {
            return nombre;
        }

        public double ObtenerPrecio()
        {
            return precio;
        }

        public int ObtenerInventario()
        {
            return inventario;
        }

        public bool Comprar(int cantidadSolicitada)
        {
            if (cantidadSolicitada <= 0)
            {
                return false; // Validación de cantidad
            }

            if (cantidadSolicitada > inventario)
            {
                return false; // Sin stock suficiente
            }

            double totalCobro = precio * cantidadSolicitada;
            inventario = inventario - cantidadSolicitada;
            return true;
        }

        public void Abastecer(int cantidadAgregar)
        {
            if (cantidadAgregar <= 0)
                return;

            inventario = inventario + cantidadAgregar;
        }

        public string MostrarVitrina()
        {
            string stockEstatus = inventario > 0 ? inventario + " disponibles" : "AGOTADO";
            return string.Format("{0,-20} ${1,-9} {2,-10}", nombre, precio, stockEstatus);
        }
    }
}