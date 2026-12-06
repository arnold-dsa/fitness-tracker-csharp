using System;
using System.Collections.Generic;

namespace FitnessTracker
{
     /// This Class holds the six activities in one List (polymorphic: the list type is Activity,
    /// the objects are Walking, Swimming, etc.) and totals the calories.
    public class ActivityLog
    {
        private List<Activity> activities;
        private double totalCalories;

        public ActivityLog()
        {
            activities = new List<Activity>();
            activities.Add(new WalkingActivity());
            activities.Add(new SwimmingActivity());
            activities.Add(new RunningActivity());
            activities.Add(new CyclingActivity());
            activities.Add(new RowingActivity());
            activities.Add(new SkippingActivity());
            totalCalories = 0;
        }

        public int Count
        {
            get { return activities.Count; }
        }

        public double TotalCalories
        {
            get { return totalCalories; }
        }

        public Activity GetActivity(int index)
        {
            return activities[index];
        }
      
        /// Calculating every activity that has metrics and adding them.
        public double CalculateTotal()
        {
            totalCalories = 0;
            for (int i = 0; i < activities.Count; i++)
            {
                if (activities[i].HasMetrics)
                {
                    totalCalories += activities[i].CalculateCalories();
                }
            }
            totalCalories = Math.Round(totalCalories, 1);
            return totalCalories;
        }

        public int CountRecorded()
        {
            int recorded = 0;
            for (int i = 0; i < activities.Count; i++)
            {
                if (activities[i].HasMetrics)
                {
                    recorded++;
                }
            }
            return recorded;
        }
       
        /// Reporting whether a goal has been met or not.
       public bool GoalAchieved(double goal)
        {
            return goal > 0 && totalCalories >= goal;
        }

        public void ResetAll()
        {
            for (int i = 0; i < activities.Count; i++)
            {
                activities[i].Reset();
            }
            totalCalories = 0;
        }    }}
