def concat_hex36(n)
  n2 = n * n
  "#{n2.to_s(16)}#{(n2 * n).to_s(36)}".upcase
end