using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXASB225
{
    class Vector
    {

        const int MAX = 101;
        private int[] v;
        private int n;



        public Vector()
        {
            n = 0;
            v = new int[MAX];
        }



        public void CargarRnd(int n1, int a, int b)
        {
            Random r = new Random();
            int i;
            n = n1;

            for (i = 1; i <= n; i++)
            {
                v[i] = r.Next(a, b);
            }
        }



        public string Descargar()
        {
            string s = "";
            int i;

            for (i = 1; i <= n; i++)
            {
                s = s + v[i] + "\x0009";
            }

            return s;
        }




        //Ejercicio 1
        public void Ejercicio1(Vector v2, ref Vector vr)
        {
            vr.n = 0;

            for (int i = 1; i <= n; i++)
            {
                if (v2.Buscar_ele(v[i]) == false)
                {
                    if (vr.Buscar_ele(v[i]) == false)
                    {
                        vr.insertar(v[i]);
                    }
                }
            }

            for (int j = 1; j <= v2.n; j++)
            {
                if (Buscar_ele(v2.v[j]) == false)
                {
                    if (vr.Buscar_ele(v2.v[j]) == false)
                    {
                        vr.insertar(v2.v[j]);
                    }
                }
            }
        }



        public bool Buscar_ele(int ele)
        {
            int i = 1;
            bool ban = false;

            while ((i <= n) && (ban == false))
            {
                if (v[i] == ele)
                {
                    ban = true;
                }
                else
                {
                    i++;
                }
            }

            return ban;
        }


        public void insertar(int ele)
        {
            n = n + 1;
            v[n] = ele;

        }




        //EJERCICIO 2

        public void IntercalarImparesPares(int a, int b)
        {
            int p = a;

          
            for (int i = a; i <= b; i++)
            {
                if (v[i] % 2 != 0) 
                {
                    intercambiar(i, p);
                    p++;
                }
            }

         
            if (a <= p - 1)
                Ordenar_Asc_Rango(a, p - 1);

            
            if (p <= b)
                Ordenar_Desc_Rango(p, b);

         
            int iImp = a;  
            int iPar = p;   

            while (iImp < iPar && iPar <= b)
            {
                
                int aux = v[iPar];

                for (int j = iPar; j > iImp + 1; j--)
                    v[j] = v[j - 1];

                v[iImp + 1] = aux;

                iImp += 2;
                iPar++;
            }
        }

        public void Ordenar_Asc_Rango(int a, int b)
        {
            for (int i = a; i <= b - 1; i++)
            {
                for (int j = i + 1; j <= b; j++)
                {
                    if (v[j] < v[i])
                    {
                        intercambiar(i, j);
                    }
                }
            }
        }

        public void Ordenar_Desc_Rango(int a, int b)
        {
            for (int i = a; i <= b - 1; i++)
            {
                for (int j = i + 1; j <= b; j++)
                {
                    if (v[j] > v[i])
                    {
                        intercambiar(i, j);
                    }
                }
            }
        }

        public void intercambiar(int a, int b)
        {
            int aux = v[a];
            v[a] = v[b];
            v[b] = aux;
        }

    }
}
