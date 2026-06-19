pipeline {
    agent any

    stages {
        stage('Clonar repositorio') {
            steps {
                echo 'Descargando el proyecto desde GitHub'
            }
        }

        stage('Restaurar dependencias') {
            steps {
                bat 'dotnet restore'
            }
        }

        stage('Compilar proyecto') {
            steps {
                bat 'dotnet build'
            }
        }

        stage('Ejecutar pruebas') {
            steps {
                bat 'dotnet test'
            }
        }

        stage('Publicar aplicacion') {
            steps {
                bat 'dotnet publish'
            }
        }
    }

    post {
        success {
            echo 'Pipeline ejecutado correctamente.'
        }

        failure {
            echo 'El pipeline falló. Revisar la consola de Jenkins.'
        }
    }
}