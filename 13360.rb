def can_alice_win(n)
  move = 10
  alice_turn = false

  while n >= move && move > 0
    n -= move
    move -= 1
    alice_turn = !alice_turn
  end

  alice_turn
end