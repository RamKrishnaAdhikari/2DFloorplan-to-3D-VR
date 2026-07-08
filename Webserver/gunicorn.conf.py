bind = "0.0.0.0:5000"
workers = 1
timeout = 120

# Logs on console
accesslog = "-"
errorlog = "-"

access_log_format = '%(h)s %(l)s %({X-Forwarded-For}i)s %(t)s "%(r)s" %(s)s %(b)s "%(f)s" "%(a)s" (Zeit: %(M)sms)'