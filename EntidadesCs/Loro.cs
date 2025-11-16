namespace EntidadesCs
{
	public class Loro
	{
		private string nombre;
		private DateTime fechaNacimiento;

		public Loro()
		{
			nombre = string.Empty;
			fechaNacimiento = DateTime.Today;
		}

		public string Nombre
		{
			set { nombre = value; }
			get { return nombre; }
		}
		public DateTime FechaNacimiento
		{
			set { fechaNacimiento = value; }
			get { return fechaNacimiento; }
		}
		public short Edad
		{
			get { return CalcularEdad(fechaNacimiento); }
		}

		private short CalcularEdad(DateTime fechaNacimiento)
		{
			return (short)(DateTime.Today.Subtract(fechaNacimiento).TotalDays / 365); // TODO calculo de edad
		}
	}
}
