def number_of_beams(bank)
  prev = 0
  total = 0

  bank.each do |row|
    count = row.count('1')
    next if count.zero?

    total += prev * count
    prev = count
  end

  total
end
