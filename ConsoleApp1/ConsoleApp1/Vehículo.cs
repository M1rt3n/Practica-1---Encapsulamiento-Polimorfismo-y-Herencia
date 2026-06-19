using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Vehiculo
    {
        private string _marca;
        public string Marca
        {
            get { return _marca; }
            set
            {
                _marca = value;
            }
        }
        public Vehiculo(string marca)
        {
            Marca = marca;
        }
        public virtual string Arrancar()
        {
            return $"El vehículo {Marca} está arrancando.";
        }
    }

    public class AutoElectrico : Vehiculo
    {
        public int Autonomia { get; set; }
        public AutoElectrico(string marca, int autonomia) : base(marca)
        {
            Autonomia = autonomia;
        }
        public override string Arrancar()
        {
            return $"[Auto Eléctrico {Marca}]. Arrancando con {Autonomia}km de autonomía restante.";
        }
        public class Camioneta: Vehiculo
        {
            public bool Traccion4x4 { get; set; }
            public Camioneta(string marca, bool traccion4x4) : base(marca)
            {
                Traccion4x4 = traccion4x4;
            }
            public override string Arrancar()
            {
                string tipoTraccion = Traccion4x4 ? "4x4 activada" : "4x2 simple";
                return $"[Camioneta {Marca}] Rugido de motor. Arrancando con tracción {tipoTraccion}.";
            }
        }
    }
}