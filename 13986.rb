def seconds_between_times(start_time, end_time)
  sh = (start_time.getbyte(0) - 48) * 10 + start_time.getbyte(1) - 48
  sm = (start_time.getbyte(3) - 48) * 10 + start_time.getbyte(4) - 48
  ss = (start_time.getbyte(6) - 48) * 10 + start_time.getbyte(7) - 48

  eh = (end_time.getbyte(0) - 48) * 10 + end_time.getbyte(1) - 48
  em = (end_time.getbyte(3) - 48) * 10 + end_time.getbyte(4) - 48
  es = (end_time.getbyte(6) - 48) * 10 + end_time.getbyte(7) - 48

  (eh - sh) * 3600 + (em - sm) * 60 + (es - ss)
end