# Elevate Broker Web

## Docker
### Build
```shell
docker build -t jrfmdev/elevate-broker-web:prod .
```
***P.S.*** Avoid using `--no-cache` as we dynamically build and update an OS to incorporate both Node and DotNet 8  

1st build or no cache builds will take quite long.

#### Locally Published Code
If you locally published code instead of letting the docker image do it then you can use the alternative Dockerfile
```shell
docker build -f ./Dockerfile  -t jrfmdev/elevate-broker-web:prod .
```
This will copy the locally published release files into the NGINX container


### Push
```shell
docker push jrfmdev/elevate-broker-web:prod
```

### Verify
You can run the container locally on localhost to verify all styles etc are pulling through correctly
```shell
docker run -it --rm --name elevate-broker-web -p 7002:80 jrfmdev/elevate-broker-web:prod
```

Then simply open the browser on `http://localhost:7002`

### Debug Build
```shell
docker build -t jrfmdev/elevate-broker-web:prod . --no-cache --progress=plain
```
