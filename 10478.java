import java.util.concurrent.ThreadLocalRandom;

class Solution {
    private final double radius;
    private final double xCenter;
    private final double yCenter;

    public Solution(double radius, double x_center, double y_center) {
        this.radius = radius;
        this.xCenter = x_center;
        this.yCenter = y_center;
    }

    public double[] randPoint() {
        ThreadLocalRandom rng = ThreadLocalRandom.current();
        double r = radius * Math.sqrt(rng.nextDouble());
        double theta = rng.nextDouble() * (2.0 * Math.PI);
        return new double[] {
            xCenter + r * Math.cos(theta),
            yCenter + r * Math.sin(theta)
        };
    }
}