IMAGE="reg.omno.ai/library/"$JOB_NAME:$BUILD_NUMBER
docker build --network=host -t $IMAGE .
docker login reg.omno.ai -u admin -p Harbor12345
docker push $IMAGE

/var/jenkins_home/bin/kubectl \
set image deployment/$JOB_NAME $JOB_NAME=$IMAGE \
--record -n default