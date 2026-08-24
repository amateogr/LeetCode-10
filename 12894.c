int differenceOfSums(int n, int m) {
    int k = n / m;
    int total = n * (n + 1) / 2;
    int num2 = m * k * (k + 1) / 2;
    return total - (num2 << 1);
}