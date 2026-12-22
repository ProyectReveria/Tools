using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AltamaneFramework.RMC_Mathematics.Proyectiles
{

    
    public class _ProyectileFunction
    {
        public IEnumerator _CooldownFromDestruction(float Cooldown, GameObject Proyectile)
        {
            yield return new WaitForSeconds(Cooldown);
            Object.Destroy(Proyectile);
        }
        public struct Proyectile_Stats
        {
            public float Proyectile_speed; 
            public float Proyectile_damage;
            public float ProyectileNumber; 
            public float Proyectile_LifeTime; 
            public float proyectile_Range; 
            public float Proyectile_Angle_OnMultiproyectile; 
        }
        /// <summary>
        /// Manages single and multiple projectile spawning and launching.
        /// Requires a GameObject containing a Rigidbody component.
        /// The projectile count is determined by Proyectile_Stats.
        /// Requires one Monobehaviour Runtime
        /// </summary>
        /// <param name="P_Stats"> Proyectile Stats</param>
        /// <param name="Proyectile"> The Proyectile Gameobject</param>
        /// <param name="_Player">the player or origin of the proyectiles</param>
        /// <param name="Player_Runtime"> the Monobehive Runtime of the Player (and only the player)</param>
        public void Proyectile_Single(Proyectile_Stats P_Stats, GameObject Proyectile, GameObject _Player, MonoBehaviour Player_Runtime) 
        {
            
            if (P_Stats.ProyectileNumber == 1)
            {
                RaycastHit _Proyectile_Information; 
                GameObject _newProyectile = Object.Instantiate(Proyectile);
                _newProyectile.transform.position = _Player.transform.position;
                _newProyectile.transform.rotation = _Player.transform.rotation;
                Vector3 _Direction = new Vector3();
                Vector3 Universal_T = _Player.transform.position + _Player.transform.forward * P_Stats.proyectile_Range;
                if ( Physics.Raycast(_Player.transform.position, _Player.transform.forward, out _Proyectile_Information, P_Stats.proyectile_Range  ))
                {
                    Universal_T = _Proyectile_Information.point;
                    
                }
                _Direction = (Universal_T - _newProyectile.transform.position).normalized;


                Rigidbody _ProgRigB = _newProyectile.GetComponent<Rigidbody>();
                _ProgRigB.AddForce(_Direction * P_Stats.Proyectile_speed); 
                
                Player_Runtime.StartCoroutine(_CooldownFromDestruction(P_Stats.Proyectile_LifeTime, _newProyectile));

                //El propio proyectil gestiona los efectos
            }

            if (P_Stats.ProyectileNumber > 1)
            {
                bool _Isrigth = false;
                bool _ProcesingP = false;
                float _Proyecle_count = P_Stats.ProyectileNumber - 1; 
                float angle = P_Stats.Proyectile_Angle_OnMultiproyectile;
                float N_P = 1;
                int Rotatin_Counter = 0;

                RaycastHit _Proyectile_Information; 
                GameObject _newProyectile = Object.Instantiate(Proyectile);
                _newProyectile.transform.position = _Player.transform.position;
                _newProyectile.transform.rotation = _Player.transform.rotation;

                List<Vector3> Directions = new List<Vector3>(); 

                Vector3 Universal_T = _Player.transform.position + _Player.transform.forward * P_Stats.proyectile_Range;
                if ( Physics.Raycast(_Player.transform.position, _Player.transform.forward, out _Proyectile_Information, P_Stats.proyectile_Range  ))
                {
                    Universal_T = _Proyectile_Information.point;
                }
                Directions.Add(Universal_T - _newProyectile.transform.position);
                Directions[0] = Directions[0].normalized;
                _ProcesingP = true; 
                while (_ProcesingP)
                {
                    Vector3 Original_P = Directions[0];

                
                    if (_Isrigth)
                    {
                        Vector3 _Toadd = Quaternion.Euler(0f, angle * N_P , 0f) * Original_P;
                        Directions.Add(_Toadd);
                        _Isrigth = false;
                        Rotatin_Counter += 1;
                    }else
                    {
                        Vector3 _Toadd = Quaternion.Euler(0f, -angle * N_P, 0f) * Original_P;
                        Directions.Add(_Toadd);
                        _Isrigth = true;
                        Rotatin_Counter += 1;
                    }

                    if (Rotatin_Counter == 2)
                    {
                        ++N_P; 
                        Rotatin_Counter = 0; 
                    }


                    _Proyecle_count -= 1; 

                    if (_Proyecle_count <= 0)
                    {
                        _ProcesingP = false;
                    }
                }

                for (int i = 0; i < Directions.Count ; ++i)
                {

                    if (i == 0)
                    {
                        Rigidbody _ProgRigB = _newProyectile.GetComponent<Rigidbody>(); 
                        _ProgRigB.AddForce(Directions[0] * P_Stats.Proyectile_speed); 

                        Player_Runtime.StartCoroutine(_CooldownFromDestruction(P_Stats.Proyectile_LifeTime, _newProyectile));
                        continue; 
                    }
                    GameObject _newMultishotP =  Object.Instantiate(Proyectile);
                    _newMultishotP.transform.position = _Player.transform.position;
                    _newMultishotP.transform.rotation = _Player.transform.rotation;

                    Rigidbody _rigb = _newMultishotP.GetComponent<Rigidbody>();

                    _rigb.AddForce(Directions[i] * P_Stats.Proyectile_speed);


                    Player_Runtime.StartCoroutine(_CooldownFromDestruction(P_Stats.Proyectile_LifeTime, _newMultishotP));
                    
                }
                
            }

        }
    }
}