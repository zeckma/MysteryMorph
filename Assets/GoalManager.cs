using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoalManager : MonoBehaviour
{
    public static GoalManager singleton;
	public int HolyWaterNeeded;
	public int HolyWaterCollected;
	public bool canEnter;
	private void Awake()
	{
		singleton = this;
	}

	public void CollectHolyWater()
	{
		HolyWaterCollected++;
		if (HolyWaterCollected >= HolyWaterNeeded)
		{
			canEnter = true;
		}
	}

}
