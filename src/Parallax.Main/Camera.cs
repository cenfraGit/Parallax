// --------------------------------------------------------------------------------
// Camera.cs
// --------------------------------------------------------------------------------

using System;
using System.IO;
using Silk.NET.GLFW;
using Silk.NET.OpenGL;

namespace Parallax;

public class Camera
{
    public Vec3 position = new Vec3(0f, 0f, 0f);
    public float yaw = 0.0f;
    public float pitch = 0.0f;

    public const float speedMultiplier = 2.0f;
    public const float speedDefault = 10.0f;
    public float sensitivity = 0.1f;

    public Mat4 view = Mat4.Identity();
    public Mat4 projection = Mat4.Identity();

    List<CameraKeyFrame> keyframes = [];

    public Camera()
    {
    }

    public Vec3 GetCameraForward()
    {
        // need to get the cam forward vector from yaw and pitch

        // opengl's z exits screen, so we start looking toward -z, right is +x, up is +y
        // maybe 0 yaw and 0 pitch at default view?

        // yaw: positive opening is ccw
        //    * 0 means looking toward -z
        //    * 90 means looking toward -x
        //    * 180 means toward +z
        //    * 270 means toward +x

        // pitch:
        //    * 0 means looking horizontally
        //    * 90 means looking up
        //    * -90 means looking down

        // the forward vector is a unit vector. we can use unit
        // circle. so how to get components for vector?

        // so for horizontal plane: working with x and z.
        // yaw of 0 means toward -z, yaw of 90 means looking toward -x.
        // sin and cos could be helpful...
        //
        // so we start at cos(0) (100% of -z), and as we open ccw,
        // we get closer to 100% of -x (sin(90))...  so
        //
        // x and z components can be something like
        // z -> -cos(a)
        // x -> -sin(a)
        // if we follow this, for a yaw of 0
        // ->   -cos(0) yields -1 (for -z)
        // ->   -sin(0) yields 0 (from -x)
        // if yaw was something like 45:
        // ->   -cos(45) yields -0.707 (z component)
        // ->   -sin(45) yields -0.707 (x component)

        // then
        // float z = -MathF.Cos(yaw * MathF.PI / 180.0f);
        // float x = -MathF.Sin(yaw * MathF.PI / 180.0f);

        // and for pitch...  so default is 0, horizontal. pitch
        // can be measured ccw from -z toward +y
        // meaning, 0 pitch is default (100% of -z), and 90 pitch is 100 of +y
        //
        // z being -cos(a)
        // y being sin(a)
        //
        // but only component missing is y...
        //
        // but looking up, looks up regardless of yaw...
        // so we only need sin(a)?
        // sin(0) -> horizontal
        // sin(90) -> toward +y
        // sin(-90) -> toward -y
        float y = MathF.Sin(pitch * MathF.PI / 180.0f);

        // but the z and x calculations only worked for a pitch of
        // 0. with pitch 0, the calculations work because the
        // slice of the sphere at height 0 uses the whole circle
        // slice. but pitch "elevates the plane" to a point in the
        // sphere where the slice is no longer the full diameter
        // circle. and the z and x calculations don't account for
        // that. the xz plane at that pitch would be outside the
        // sphere, so forward vector would not be unit

        // 0 pitch means 100% of the sphere diameter (at that
        // "slice"). and 90 pitch would mean 0% of the
        // diameter. it can't be linear because otherwise it
        // wouldnt be a sphere, it'd have some triangle shape.
        // we could try cos:
        // cos(0) -> slice at 100% of diameter
        // cos(90) -> slice at 0% of diameter
        // so we can use this cos as a factor of the calculation?
        float z = -MathF.Cos(yaw * MathF.PI / 180.0f) * MathF.Cos(pitch * MathF.PI / 180.0f);
        float x = -MathF.Sin(yaw * MathF.PI / 180.0f) * MathF.Cos(pitch * MathF.PI / 180.0f);

        return new Vec3(x, y, z);
    }

    public void UpdateView()
    {
        Vec3 camForward = GetCameraForward();
        Vec3 worldUp = new Vec3(0f, 1f, 0f);
        Vec3 right = Vec3.Normalize(Vec3.Cross(camForward, worldUp));

        view = Mat4.LookAt(position, position + camForward, new Vec3(0f, 1f, 0f));
    }

    public virtual void AddKeyframe(float t, Vec3 position, float yaw, float pitch)
    {
        keyframes.Add(new CameraKeyFrame(t, position, yaw, pitch));
    }

    public void UpdateAt(float t)
    {
        int i; // found keyframe index
        for (i = 0; i < keyframes.Count; i++)
        {
            // if this time is greater than the keyframes time, means
            // we found the bottom match
            if (t < keyframes[i].Time)
                break;
        }
        i--; // ... found upper match?

        if (i+1 >= keyframes.Count) return;

        // keyframes in range:
        CameraKeyFrame k1 = keyframes[i];
        CameraKeyFrame k2 = keyframes[i+1];

        float x = AnimationUtils.InterpolateLinear(k1.Time, k1.Position.X, k2.Time, k2.Position.X, t);
        float y = AnimationUtils.InterpolateLinear(k1.Time, k1.Position.Y, k2.Time, k2.Position.Y, t);
        float z = AnimationUtils.InterpolateLinear(k1.Time, k1.Position.Z, k2.Time, k2.Position.Z, t);

        this.position = new Vec3(x, y, z);
        this.yaw = AnimationUtils.InterpolateLinear(k1.Time, k1.Yaw, k2.Time, k2.Yaw, t);
        this.pitch = AnimationUtils.InterpolateLinear(k1.Time, k1.Pitch, k2.Time, k2.Pitch, t);
    }
}

public struct CameraKeyFrame(float time, Vec3 position, float yaw, float pitch)
{
    public float Time = time;
    public Vec3 Position = position;
    public float Yaw = yaw;
    public float Pitch = pitch;
}