def find_the_winner(n, k)
  winner = 0
  (2..n).each do |i|
    winner = (winner + k) % i
  end
  winner + 1
end
