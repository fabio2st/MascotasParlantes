namespace EntidadesCs
{
	public class Loro
	{
		private string _nombre;
		private DateTime _fechaNacimiento;
		private List<string> _memoria;
		public Loro()
		{
			_nombre = "";
			_fechaNacimiento = DateTime.MinValue;
			_memoria = new List<string>();
		}
		public Loro(string nombre, DateTime fechaNacimiento)
		{
			Nombre = nombre;
			FechaNacimiento = fechaNacimiento;
			_memoria = new List<string>();
		}
		public string Nombre
		{
			get
			{
				return _nombre;
			}
			set
			{
				_nombre = value;
			}
		}
		public DateTime FechaNacimiento
		{
			get
			{
				return _fechaNacimiento;
			}
			set
			{
				_fechaNacimiento = value;
			}
		}
		public byte Edad => CalcularEdad(FechaNacimiento);
		private byte CalcularEdad(DateTime fechaNacimiento)
		{
			DateTime fechaActual = DateTime.Today;
			byte años = (byte)(fechaActual.Year - FechaNacimiento.Year);
			if (fechaActual.Month < FechaNacimiento.Month ||
			   (fechaActual.Month == FechaNacimiento.Month && fechaActual.Day < FechaNacimiento.Day))
			{
				años--;
			}
			return años;
		}
		public virtual void Escuchar(string frase)
		{
			if (_memoria is null)
			{
				_memoria = new List<string>();
			}
			_memoria.Add(frase);
		}

		private int indiceHablar = 0;
		public string Hablar()
		{
			if (_memoria.Count == 0)
			{
				return string.Empty;
			}
			if (indiceHablar >= _memoria.Count)
			{
				indiceHablar = 0;
			}
			string resultado = string.Join(" ", _memoria.GetRange(0, indiceHablar + 1));
			indiceHablar++;
			return resultado;
		}
		public override string ToString()
		{
			return "Loro " + Nombre;
		}
	}
}
