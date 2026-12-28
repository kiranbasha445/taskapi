#!/usr/bin/env bash
STATUS=$(curl -s -o /dev/null -w "%{http_code}" http://localhost/weatherforecast)

if [ "$STATUS" = "200" ]; then
  echo "$(date) OK"
  exit 0
else
  echo "$(date) FAILED status=$STATUS"
  exit 1
fi
