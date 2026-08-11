namespace sess06_abstract_classes_and_interfaces
   
{
    /// <summary>
    /// Abstract Triangle class that inherrits from the Shape class in sess05. The Triangle class will be
    /// used as the base class for all Triangles
    /// </summary>
    public abstract class Triangle : Shape
    {
        /// <summary>
        /// Calculates the area of the triangle.
        /// </summary>
        /// <returns>The area of the triangle as a float</returns>
        public abstract float calcArea();

    }
}
