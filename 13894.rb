def traffic_signal(timer)
  return "Green" if timer == 0
  return "Orange" if timer == 30
  return "Red" if timer > 30 && timer <= 90

  "Invalid"
end