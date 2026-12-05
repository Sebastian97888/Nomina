namespace Nomina
{
    internal class EmpleadoSueldoBaseMasComision : EmpleadoPorComision
    {
        public decimal SueldoBase { get; private set; }
        public EmpleadoSueldoBaseMasComision(string nombre, string codigo, decimal sueldoBase, decimal ventasBrutas, decimal tarifaComision)
            : base(nombre, codigo, ventasBrutas, tarifaComision)
        {
            SueldoBase = sueldoBase;
        }
        public override decimal CalcularSalario()
        {
            return (SueldoBase * 15.00m) + base.CalcularSalario();
        }
        public override string ToString()
        {
            return $"{base.ToString()}, Sueldo Base: {SueldoBase:C}, Salario Total: {CalcularSalario():C}";
        }
    
    }
}
