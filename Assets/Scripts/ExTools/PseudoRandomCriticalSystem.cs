using System;

namespace ExTools
{
    /// <summary>
    /// Represents a pseudo-random critical hit system to manage critical chance computation
    /// using a dynamic probability scaling mechanism. This system ensures more consistent
    /// results over consecutive trials and mitigates the streakiness of purely random distributions.
    /// </summary>
    public class PseudoRandomCriticalSystem
    {
        private double P;
        private double C;
        
        public double NextCritChance => Math.Min(1.0, C * attack_count_);

        public PseudoRandomCriticalSystem(double p)
        {
            P = p;
            C=CalculateProbabilityIncrement(p);
        }

        public void ResetCalculateProbabilityIncrement(double p)
        {
            P = p;
            C = CalculateProbabilityIncrement(p);
            attack_count_ = 1;
        }

        private double PFromC(double c)
        {
            double d_pre_success_p = 0d;
            double d_pe = 0d;
            int n_max_fail = (int)Math.Ceiling(1d / c);
            for (int i = 1; i <= n_max_fail; i++)
            {
                var d_cur_p = Math.Min(1d,i*c)*(1-d_pre_success_p);
                d_pre_success_p += d_cur_p;
                d_pe += i * d_cur_p;
            }

            return 1d / d_pe;
        }

        /// <summary>
        /// Calculates the probability increment value based on the input probability.
        /// This value is used to determine a consistent probability scaling factor.
        /// </summary>
        /// <param name="p">The input probability value, which must be between 0 and 1.</param>
        /// <returns>The calculated probability increment, representing a step value for scaling the probability.</returns>
        private double CalculateProbabilityIncrement(double p)
        {
            double d_up = p;
            double d_low = 0d;
            double d_mid;
            double d_p_last = 1d;
            while (true)
            {
                d_mid = (d_up + d_low) / 2d;
                double d_p_tested = PFromC(d_mid);
                if (Math.Abs(d_p_tested-d_p_last)<= 0.00005d)
                {
                    break;
                }

                if (d_p_tested > p)
                {
                    d_up = d_mid;
                }
                else
                    d_low = d_mid;
                d_p_last = d_p_tested;
            }

            return d_mid;
        }
        
        private int attack_count_ = 1;

        /// <summary>
        /// Attempts to perform a critical hit based on the current probability and attack count within the system.
        /// The critical chance increases with the number of consecutive attempts until a critical hit occurs, resetting the count.
        /// </summary>
        /// <returns>True if a critical hit is successfully triggered; otherwise, false.</returns>
        public bool TryCritical()
        {
            if (new Random().NextDouble()<=NextCritChance)
            {
                attack_count_ = 1;
                return true;
            }

            attack_count_++;
            return false;
        }

        public void ResetCounter()
        {
            attack_count_ = 1;
        }
    }
}
