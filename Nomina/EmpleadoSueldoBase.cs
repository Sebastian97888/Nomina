namespace Nomina
{
    internal class EmpleadoSueldoBase : Empleado
    {
        public decimal SueldoBase { get; private set; }
        public EmpleadoSueldoBase(string nombre, string codigo, decimal sueldoBase)
            : base(nombre, codigo)
        {
            SueldoBase = sueldoBase;
        }
        public override decimal CalcularSalario()
        {
            return SueldoBase * 15.00m;
        }
        public override string ToString()
        {
            return $"{base.ToString()}, Sueldo Base(diario): {SueldoBase:C} Sueldo Total: {CalcularSalario():C}";
        }
    }

}

