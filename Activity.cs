using System;

namespace FitnessTracker
{
    /// This Class is an abstract parent which will demonstrating polymorphism as stated below:
    /// Every fitness activity has a name, 3 metrics, and a way to work out calories.
    /// Child classes inherit this and supply their own formula 
   
    public abstract class Activity
    {
        // Constants used by the formulas are of an average adult
        protected const double BodyWeightKg = 70.0;
        protected const double AgeYears = 30.0;

        // demonstrating encapsulation : Private attributes.
        private string name;
        private string[] metricNames;
        private double[] maxValues;
        private double[] metricValues;
        private bool hasMetrics;
        private double caloriesBurned;

        protected Activity(string activityName,
                           string metric1, string metric2, string metric3,
                           double max1, double max2, double max3)
        {
            name = activityName;
            metricNames = new string[] { metric1, metric2, metric3 };
            maxValues = new double[] { max1, max2, max3 };
            metricValues = new double[3];
            hasMetrics = false;
            caloriesBurned = 0;
        }

        public string Name
        {
            get { return name; }
        }

        public bool HasMetrics
        {
            get { return hasMetrics; }
        }

        public double CaloriesBurned
        {
            get { return caloriesBurned; }
        }

        // Child classes read the metrics through these protected properties.
        protected double Metric1 { get { return metricValues[0]; } }
        protected double Metric2 { get { return metricValues[1]; } }
        protected double Metric3 { get { return metricValues[2]; } }

        public string GetMetricName(int index)
        {
            return metricNames[index];
        }

        public double GetMaxValue(int index)
        {
            return maxValues[index];
        }

         /// Stores the three metrics after checking each is above zero and not above its maximum.
        /// Throws ArgumentException (with a helpful message) if any value is unreasonable.
        public void SetMetrics(double first, double second, double third)
        {
            double[] incoming = new double[] { first, second, third };
            for (int i = 0; i < 3; i++)
            {
                if (incoming[i] <= 0)
                {
                    throw new ArgumentException(name + ": " + metricNames[i] + " must be greater than zero.");
                }
                if (incoming[i] > maxValues[i])
                {
                    throw new ArgumentException(name + ": " + metricNames[i] +
                                                " cannot be more than " + maxValues[i] + ".");
                }
            }
            metricValues = incoming;
            hasMetrics = true;
        }
       
        /// Works out and stores the calories burned for the stored metrics.
        public double CalculateCalories()
        {
            if (!hasMetrics)
            {
                throw new InvalidOperationException("Enter the metrics for " + name + " first.");
            }
            caloriesBurned = Math.Round(Compute(), 1);
            return caloriesBurned;
        }

        public void Reset()
        {
            metricValues = new double[3];
            hasMetrics = false;
            caloriesBurned = 0;
        }

        /// The activity-specific formula. Each child class overrides this.
        protected abstract double Compute();

        /// Heart-rate based energy estimate (Keytel et al., 2005 - adult male), in kcal.
        /// Shared by the activities that record heart rate.
        protected double HeartRateCalories(double heartRate, double minutes)
        {
            double perMinute = (-55.0969 + 0.6309 * heartRate + 0.1988 * BodyWeightKg + 0.2017 * AgeYears) / 4.184;
            return Math.Max(0, perMinute * minutes);
        }
      
        /// MET based estimate: kcal = MET x body weight (kg) x hours.
        protected double MetCalories(double met, double minutes)
        {
            return met * BodyWeightKg * (minutes / 60.0);
        }
    }}
