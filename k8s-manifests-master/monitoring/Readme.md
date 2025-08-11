## Add repo
helm repo add prometheus-community https://prometheus-community.github.io/helm-charts

## install prometheus operator
helm install prometheus-stack prometheus-community/kube-prometheus-stack --namespace monitoring

## clone git repo
https://github.com/prometheus-operator/kube-prometheus#installing
git clone https://github.com/prometheus-operator/kube-prometheus.git

## install
kubectl apply -f manifest/  (inside cloned git repo)

## current password
admin
gr@s3tel