using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class GravityAttractor : MonoBehaviour
{
    public static List<GravityAttractor> GravityAttractors;

    private Rigidbody rb;
    public Rigidbody RB { get { return rb; } }

    private void OnEnable()
    {
        AddToAttractors();
    }
    private void OnDisable()
    {
        RemoveFromAttractors();
    }

    public void AddToAttractors()
    {
        if(GravityAttractors == null)
        {
            GravityAttractors = new List<GravityAttractor>();
        }

        if(!GravityAttractors.Contains(this))
        {
            rb = GetComponent<Rigidbody>();          
            GravityAttractors.Add(this);
        }
    }
    public void RemoveFromAttractors()
    {
        if(GravityAttractors != null)
        {
            if(GravityAttractors.Contains(this))
            {
                GravityAttractors.Remove(this);
            }
        }
    }
}