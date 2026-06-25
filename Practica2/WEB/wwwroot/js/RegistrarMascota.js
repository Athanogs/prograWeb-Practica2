$(function () {

    $("#RegistrarMascota").validate({
        rules: {
            Nombre: {
                required: true
            },
            Especie: {
                required: true
            },
            Raza: {
                required: true
            },
            Peso: {
                required: true,
                number: true,
                min: 0.01
            },
            IdCliente: {
                required: true
            }
        },

        messages: {
            Nombre: {
                required: "Campo Obligatorio"
            },
            Especie: {
                required: "Campo Obligatorio"
            },
            Raza: {
                required: "Campo Obligatorio"
            },
            Peso: {
                required: "Campo Obligatorio",
                number: "Ingrese un peso válido",
                min: "El peso debe ser mayor a 0"
            },
            IdCliente: {
                required: "Debe seleccionar un cliente"
            }
        },

        errorElement: "span",

        errorPlacement: function (error, element) {
            error.addClass("text-danger small");
            element.closest(".form-group").append(error);
        },

        highlight: function (element) {
            $(element).addClass("is-invalid");
        },

        unhighlight: function (element) {
            $(element).removeClass("is-invalid").addClass("is-valid");
        },

        submitHandler: function (form) {
            form.submit();
        }
    });

});