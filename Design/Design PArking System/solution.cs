public class ParkingSystem {
    int[] carSpace = new int[3];

    public ParkingSystem(int big, int medium, int small) {
        carSpace[0] = big;
        carSpace[1] = medium;
        carSpace[2] = small;
    }
    
    public bool AddCar(int carType) {
        if(carSpace[carType - 1] > 0){
            carSpace[carType - 1]--;
            return true;
        }
        else return false;
    }
}

/**
 * Your ParkingSystem object will be instantiated and called as such:
 * ParkingSystem obj = new ParkingSystem(big, medium, small);
 * bool param_1 = obj.AddCar(carType);
 */
