$(function () {

    $("#RegistrarCliente").validate({
        rules: {
            Cedula: {
                required: true,
                digits: true
            },
            Nombre: {
                required: true
            },
            CorreoElectronico: {
                required: true,
                email: true
            },
        },
        messages: {
            Cedula: {
                required: "Campo Obligatorio",
                digits: "Solo se permiten números"
            },
            Nombre: {
                required: "Campo Obligatorio"
            },
            CorreoElectronico: {
                required: "Campo Obligatorio",
                email: "Ingrese un correo válido"
            },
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