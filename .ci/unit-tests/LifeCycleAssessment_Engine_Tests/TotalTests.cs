/*
 * This file is part of the Buildings and Habitats object Model (BHoM)
 * Copyright (c) 2015 - 2027, the respective contributors. All rights reserved.
 *
 * Each contributor holds copyright over their respective contributions.
 * The project versioning (Git) records all such contribution source information.
 *                                           
 *                                                                              
 * The BHoM is free software: you can redistribute it and/or modify         
 * it under the terms of the GNU Lesser General Public License as published by  
 * the Free Software Foundation, either version 3.0 of the License, or          
 * (at your option) any later version.                                          
 *                                                                              
 * The BHoM is distributed in the hope that it will be useful,              
 * but WITHOUT ANY WARRANTY; without even the implied warranty of               
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the                 
 * GNU Lesser General Public License for more details.                          
 *                                                                            
 * You should have received a copy of the GNU Lesser General Public License     
 * along with this code. If not, see <https://www.gnu.org/licenses/lgpl-3.0.html>.      
 */

using AutoBogus;
using BH.Engine.LifeCycleAssessment;
using BH.oM.LifeCycleAssessment;
using BH.oM.LifeCycleAssessment.MaterialFragments;
using BH.oM.LifeCycleAssessment.Results;
using BH.oM.Physical.Materials;
using BH.oM.Test.NUnit;
using FluentAssertions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BH.Tests.Engine.LifeCycleAssessment
{
    public class TotalTests : NUnitTest
    {
        /***************************************************/
        /****   Public Methods                          ****/
        /***************************************************/

        [TestCaseSource(typeof(DataSource), nameof(DataSource.DummyMetrics), new object[] { 1, 0, false })]
        [Description("Tests the Total extension method for environmental metrics by verifying that the total value correctly handles combination modules and avoids double-counting. Tests various combination scenarios including A1toA3, B-modules, and C-modules.")]
        public void Total(IEnvironmentalMetric metricFactors)
        {
            double tol = 1e-12;
            metricFactors.Total().Should().BeApproximately(17, tol, "Initial value");

            metricFactors.Indicators[oM.LifeCycleAssessment.Module.A1toA3] = 3;
            metricFactors.Total().Should().BeApproximately(17, tol, "A1toA3");

            metricFactors.Indicators[oM.LifeCycleAssessment.Module.B1toB3] = 3;
            metricFactors.Total().Should().BeApproximately(17, tol, "B1toB3");

            metricFactors.Indicators[oM.LifeCycleAssessment.Module.B4toB5] = 2;
            metricFactors.Total().Should().BeApproximately(17, tol, "B4toB5");

            metricFactors.Indicators[oM.LifeCycleAssessment.Module.B1toB5] = 5;
            metricFactors.Total().Should().BeApproximately(17, tol, "B1toB5");

            metricFactors.Indicators[oM.LifeCycleAssessment.Module.B1toB7] = 7;
            metricFactors.Total().Should().BeApproximately(17, tol, "B1toB7");

            metricFactors.Indicators[oM.LifeCycleAssessment.Module.C3toC4] = 2;
            metricFactors.Total().Should().BeApproximately(17, tol, "C3toC4");

            metricFactors.Indicators[oM.LifeCycleAssessment.Module.C1toC4] = 4;
            metricFactors.Total().Should().BeApproximately(17, tol, "C1toC4");


        }

        /***************************************************/

        [TestCaseSource(typeof(DataSource), nameof(DataSource.DummyMetrics), new object[] { 1, 0, false })]
        [Description("Tests the ATotal extension method by verifying that only A-phase modules (A1-A5 and their sub-modules) are included in the total calculation. Tests proper handling of A1toA3 combinations and A5 sub-modules (A5_1 through A5_4).")]
        public void TotalA(IEnvironmentalMetric metricFactors)
        {
            double tol = 1e-12;
            metricFactors.ATotal().Should().BeApproximately(5, tol, "Initial value");

            metricFactors.Indicators[oM.LifeCycleAssessment.Module.A1toA3] = 3;
            metricFactors.ATotal().Should().BeApproximately(5, tol, "A1toA3");

            metricFactors.Indicators.Remove(oM.LifeCycleAssessment.Module.A5);
            metricFactors.Indicators[oM.LifeCycleAssessment.Module.A5_1] = 1;
            metricFactors.Indicators[oM.LifeCycleAssessment.Module.A5_2] = 1;
            metricFactors.Indicators[oM.LifeCycleAssessment.Module.A5_3] = 1;
            metricFactors.Indicators[oM.LifeCycleAssessment.Module.A5_4] = 1;

            metricFactors.ATotal().Should().BeApproximately(8, tol, "A5 sub modules");
        }

        /***************************************************/

        [TestCaseSource(typeof(DataSource), nameof(DataSource.DummyMetrics), new object[] { 1, 0, false })]
        [Description("Tests the BTotal extension method by verifying that only B-phase modules (B1-B7 and their combinations) are included in the total calculation. Tests proper handling of B1toB3, B4toB5, B1toB5, and B1toB7 combination modules.")]
        public void TotalB(IEnvironmentalMetric metricFactors)
        {
            double tol = 1e-12;
            metricFactors.BTotal().Should().BeApproximately(7, tol, "Initial value");
            metricFactors.Indicators[oM.LifeCycleAssessment.Module.B1toB3] = 3;
            metricFactors.BTotal().Should().BeApproximately(7, tol, "B1toB3");

            metricFactors.Indicators[oM.LifeCycleAssessment.Module.B4toB5] = 2;
            metricFactors.BTotal().Should().BeApproximately(7, tol, "B4toB5");

            metricFactors.Indicators[oM.LifeCycleAssessment.Module.B1toB5] = 5;
            metricFactors.BTotal().Should().BeApproximately(7, tol, "B1toB5");

            metricFactors.Indicators[oM.LifeCycleAssessment.Module.B1toB7] = 7;
            metricFactors.BTotal().Should().BeApproximately(7, tol, "B1toB7");
        }

        /***************************************************/

        [TestCaseSource(typeof(DataSource), nameof(DataSource.DummyMetrics), new object[] { 1, 0, false })]
        [Description("Tests the CTotal extension method by verifying that only C-phase modules (C1-C4 and their combinations) are included in the total calculation. Tests proper handling of C3toC4 and C1toC4 combination modules.")]
        public void TotalC(IEnvironmentalMetric metricFactors)
        {
            double tol = 1e-12;
            metricFactors.CTotal().Should().BeApproximately(4, tol, "Initial value");

            metricFactors.Indicators[oM.LifeCycleAssessment.Module.C3toC4] = 2;
            metricFactors.CTotal().Should().BeApproximately(4, tol, "C3toC4");

            metricFactors.Indicators[oM.LifeCycleAssessment.Module.C1toC4] = 4;
            metricFactors.CTotal().Should().BeApproximately(4, tol, "C1toC4");
        }

        /***************************************************/

    }
}




