using System;
using UnityEngine;
using Random = System.Random;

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
        
        private bool is_initialized_ = false;
        
        public PseudoRandomCriticalSystem(double p)
        {
            if (p <=0)
            {
                Debug.LogWarning("警告！暴击率为0会导致算数溢出不允许进行计算!");
                return;
            }
            P = p;
            C=CalculateProbabilityIncrement(p);

            is_initialized_ = true;
        }

        /// <summary>
        /// Resets and recalculates the probability increment value based on the input probability.
        /// This method ensures the critical hit system is reinitialized with the provided probability.
        /// </summary>
        /// <param name="p">The new input probability value, which must be greater than 0. A value less than or equal to 0 will invalidate the system.</param>
        public void ResetCalculateProbabilityIncrement(double p)
        {
            if (p<=0)
            {
                Debug.LogWarning("警告！暴击率为0会导致算数溢出不允许进行计算!");
                is_initialized_ = false;
                return;
            }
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
        /// Determines whether an attack results in a critical hit based on the current critical chance and attack count.
        /// Updates the internal state of the critical system to adjust probabilities for later attempts.
        /// </summary>
        /// <returns>A boolean value indicating whether the attack is a critical hit (true) or not (false).</returns>
        public bool TryCritical()
        {
            if (!is_initialized_)
            {
                return false;
            }
            if (new Random().NextDouble()<=NextCritChance)
            {
                attack_count_ = 1;
                return true;
            }

            attack_count_++;
            return false;
        }

        /// <summary>
        /// Resets the internal critical hit counter to its initial state.
        /// This method ensures that the critical hit calculation restarts
        /// from a clean state without carrying over any previous attack attempts.
        /// </summary>
        public void ResetCounter()
        {
            attack_count_ = 1;
        }
    }
}
