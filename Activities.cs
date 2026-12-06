using System;

namespace FitnessTracker
{
    // Contains 6 Classes which are the user fitness activities .
    // Each INHERITS Activity and OVERRIDES Compute().
    // Formulas are based on the Compendium of Physical Activities (MET values) and the
    // Keytel heart-rate equation - see references

    public class WalkingActivity : Activity
    {
        public WalkingActivity()
            : base("Walking", "Steps", "Distance (km)", "Time taken (minutes)", 100000, 100, 1440)
        {
        }

        protected override double Compute()
        {
            double speedKmh = Metric2 / (Metric3 / 60.0);
            double met;
            if (speedKmh < 3.2) { met = 2.8; }
            else if (speedKmh < 4.8) { met = 3.5; }
            else if (speedKmh < 6.4) { met = 4.3; }
            else { met = 5.0; }
            return MetCalories(met, Metric3);
        }
    }

   
    public class SwimmingActivity : Activity
    {
        public SwimmingActivity()
            : base("Swimming", "Number of laps", "Time taken (minutes)", "Average heart rate (bpm)", 500, 600, 220)
        {
        }

        protected override double Compute()
        {
            return HeartRateCalories(Metric3, Metric2);
        }
    }

    
    public class RunningActivity : Activity
    {
        public RunningActivity()
            : base("Running", "Distance (km)", "Time taken (minutes)", "Elevation gain (m)", 100, 1440, 5000)
        {
        }

        protected override double Compute()
        {
            // Net cost of running is about 1.036 kcal per kg per km.
            double flatCalories = 1.036 * BodyWeightKg * Metric1;
            // Climbing: work = m * g * h, converted to kcal, ~25% muscle efficiency.
            double climbCalories = (BodyWeightKg * 9.81 * Metric3) / 4184.0 / 0.25;
            return flatCalories + climbCalories;
        }
    }

 
    public class CyclingActivity : Activity
    {
        public CyclingActivity()
            : base("Cycling", "Distance (km)", "Time taken (minutes)", "Elevation gain (m)", 500, 1440, 8000)
        {
        }

        protected override double Compute()
        {
            double speedKmh = Metric1 / (Metric2 / 60.0);
            double met;
            if (speedKmh < 16) { met = 6.8; }
            else if (speedKmh < 19) { met = 8.0; }
            else if (speedKmh < 22) { met = 10.0; }
            else { met = 12.0; }
            double climbCalories = (BodyWeightKg * 9.81 * Metric3) / 4184.0 / 0.25;
            return MetCalories(met, Metric2) + climbCalories;
        }
    }

   
    public class RowingActivity : Activity
    {
        public RowingActivity()
            : base("Rowing", "Number of strokes", "Time taken (minutes)", "Average power (watts)", 20000, 600, 1000)
        {
        }

        protected override double Compute()
        {
            // Mechanical work (J) = watts x seconds; ~24% efficiency; 4184 J per kcal.
            double joules = Metric3 * Metric2 * 60.0;
            return joules / 4184.0 / 0.24;
        }
    }

    
    public class SkippingActivity : Activity
    {
        public SkippingActivity()
            : base("Skipping rope", "Number of jumps", "Time taken (minutes)", "Average heart rate (bpm)", 30000, 300, 220)
        {
        }

        protected override double Compute()
        {
            double jumpsPerMinute = Metric1 / Metric2;
            double met;
            if (jumpsPerMinute < 100) { met = 8.8; }
            else if (jumpsPerMinute < 120) { met = 11.8; }
            else { met = 12.3; }
            double byActivity = MetCalories(met, Metric2);
            double byHeartRate = HeartRateCalories(Metric3, Metric2);
            // Average the two estimates so every metric contributes.
            return (byActivity + byHeartRate) / 2.0;
        }
    }
}
