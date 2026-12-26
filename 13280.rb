def convert_date_to_binary(date)
  "#{date[0, 4].to_i.to_s(2)}-#{date[5, 2].to_i.to_s(2)}-#{date[8, 2].to_i.to_s(2)}"
end