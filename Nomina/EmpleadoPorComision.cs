namespace Nomina
{
    internal class EmpleadoPorComision : Empleado
    {
        public decimal VentasBrutas { get; private set; }
        public decimal TarifaComision { get; private set; }
        public EmpleadoPorComision(string nombre, string codigo, decimal ventasBrutas, decimal tarifaComision)
            : base(nombre, codigo)
        {
            VentasBrutas = ventasBrutas;
            TarifaComision = tarifaComision;
        }
        public override decimal CalcularSalario()
        {
            return VentasBrutas * TarifaComision;
        }
        public override string ToString()
        {
            return $"{base.ToString()}, Ventas Brutas: {VentasBrutas:C}, Tarifa Comisión: {TarifaComision:P}, Salario Total: {CalcularSalario():C}";
        }

    }
}
