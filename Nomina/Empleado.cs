namespace Nomina
{
    internal abstract class Empleado
    {
        public string Nombre { get; private set; }
        public string Codigo { get; private set; }

        public Empleado(string nombre, string codigo)
        {
            Nombre = nombre;
            Codigo = codigo;
        }

        public abstract decimal CalcularSalario();

        public override string ToString()
        {
            return $"Nombre: {Nombre}, Código: {Codigo}";
        }

        public virtual void MostrarInformacion()
        {
            Console.WriteLine(this.ToString());
        }
    }
}
