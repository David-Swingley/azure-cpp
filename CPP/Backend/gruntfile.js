module.exports = function (grunt) {
    grunt.initConfig({
        clean: ["temp/"],
        concat: {
            all: {
                src: ['wwwroot/js/modals/events.js', 'wwwroot/js/modals/modal.js', 'wwwroot/js/modals/timeout.js', 'wwwroot/js/modals/confirm.js', 'wwwroot/js/modals/custom/renewal.js', 'wwwroot/js/modals/custom/setShipping.js', 'wwwroot/js/modals/custom/replacement.js', 'wwwroot/js/modals/custom/setShipDate.js', 'wwwroot/js/modals/custom/addLocation.js', 'wwwroot/js/modals/custom/reshipment.js', 'wwwroot/js/modals/custom/bulkReshipment.js', 'wwwroot/js/modals/custom/editBulkReshipment.js', 'wwwroot/js/modals/custom/addInitialLocation.js', 'wwwroot/js/modals/custom/updateOrder.js', 'wwwroot/js/modals/custom/multiOrderReshipment.js'],
                dest: 'wwwroot/js/modals/modals.js'
            }
        },
        jshint: {
            files: ['wwwroot/js/modals/modals.js'],
            options: {
                '-W069': false,
                'esversion': 6
            }
        },
        uglify: {
            options: {
                output: {
                    comments: false
                }
            },
            aggrid: {
                src: ['wwwroot/lib/ag-grid/ag-grid-enterprise.noStyle.js'],
                dest: 'wwwroot/lib/ag-grid/ag-grid-enterprise.noStyle.min2.js'
            },
            modals: {
                src: ['wwwroot/js/modals/modals.js'],
                dest: 'wwwroot/js/modals/modals.min.js'
            }
        },
        watch: {
            files: ["wwwroot/js/*.js"],
            tasks: ["all"]
        }
    });

    grunt.loadNpmTasks("grunt-contrib-clean");
    grunt.loadNpmTasks('grunt-contrib-jshint');
    grunt.loadNpmTasks('grunt-contrib-concat');
    grunt.loadNpmTasks('grunt-contrib-uglify-es');

    grunt.registerTask("all", ['clean', 'concat', 'jshint', 'uglify']);
};

