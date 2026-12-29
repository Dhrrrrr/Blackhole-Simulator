using BlackholeProject.Core.Physics;
using BlackholeProject.Core.Objects;
using Brutal.Numerics;

namespace BlackholeProject.Core.Math
{
    public class IntegratorSystem
    {
        private float BaseStepSize;
        private float AccBarrier;
        private PhysicsEngine Differential;
        private bool DynamicStepSize = false;

        /// <summary>
        /// This handles the different integrator types, deciding step size and general math management.
        /// </summary>
        /// <param name="stepSize">Sets the base step size. May not hold in reality if dynamic step size is enabled</param>
        /// <param name="integratorAccuracyBarrier">The barrier for the magnitude of the differential vector that decides if the object uses a lesser or more accurate integrator</param>
        /// <param name="physEng">Physics engine for the integrator to use to calculate differentials</param>
        public IntegratorSystem(float stepSize, float integratorAccuracyBarrier, PhysicsEngine physEng, bool dynamicSteps)
        {
            BaseStepSize = stepSize;
            Differential = physEng;
            AccBarrier = integratorAccuracyBarrier;
        }

        /// <summary>
        /// Updates an objects location using the integrators
        /// </summary>
        /// <param name="obj">Object being updated. </param>
        public void UpdateObject(ref Objects.Object x)
        {
            
        }

        /// <summary>
        /// Calculate the differential for a given object
        /// </summary>
        /// <returns>The new double4 for the location of the object</returns>
        private double4? CalculateLocation(Objects.Object x)
        {
            return null;
        }

        /// <summary>
        /// Returns the integrator that should be used based on current object knowledge
        /// </summary>
        /// <returns></returns>
        private Integrator? SetupIntegrator()
        {
            return null;
        }

        /// <summary>
        /// Decides the step size for the integrator to use. Either uses dynamic or returns the base step size.
        /// </summary>
        /// <param name="x">Object to decide for</param>
        /// <returns>The step size that should be used for this specific object</returns>
        private float GetStepSize(Objects.Object x)
        {
            return BaseStepSize;
        }
    }
}
